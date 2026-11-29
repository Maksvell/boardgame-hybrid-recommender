import React, { useCallback, useEffect, useRef, useState } from "react";
import {
  Alert,
  Box,
  Button,
  Chip,
  CircularProgress,
  Paper,
  Typography,
} from "@mui/material";
import { Autorenew as RefitIcon } from "@mui/icons-material";
import { recommenderService } from "../../../services/recommenderService";
import { RecommenderStatus } from "../../../models/Recommender/RecommenderStatus";
import { recommenderPanel } from "./recommenderPanelStyles";

const POLL_INTERVAL_MS = 3000;

type Notice = { severity: "success" | "info" | "error"; text: string } | null;

/** Стан моделей рекомендаційного модуля та запуск їх перерахунку (/refit). */
export const RecommenderPanel: React.FC = () => {
  const [status, setStatus] = useState<RecommenderStatus | null>(null);
  const [loading, setLoading] = useState(true);
  const [unavailable, setUnavailable] = useState(false);
  const [starting, setStarting] = useState(false);
  const [notice, setNotice] = useState<Notice>(null);
  const pollRef = useRef<number | null>(null);
  const fittedBeforeRef = useRef<string | undefined>(undefined);

  const stopPolling = () => {
    if (pollRef.current !== null) {
      window.clearInterval(pollRef.current);
      pollRef.current = null;
    }
  };

  const loadStatus = useCallback(async () => {
    try {
      const data = await recommenderService.getStatus();
      setStatus(data);
      setUnavailable(false);
      return data;
    } catch {
      setUnavailable(true);
      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  // поки модуль перераховує моделі, періодично оновлюємо стан і повідомляємо про результат
  const startPolling = useCallback(() => {
    stopPolling();
    pollRef.current = window.setInterval(async () => {
      const data = await loadStatus();
      if (!data || data.refitting) return;
      stopPolling();
      if (data.lastRefitError) {
        setNotice({ severity: "error", text: `Refit failed: ${data.lastRefitError}` });
      } else if (data.fittedAt !== fittedBeforeRef.current) {
        setNotice({ severity: "success", text: `Models refitted at ${data.fittedAt}` });
      }
    }, POLL_INTERVAL_MS);
  }, [loadStatus]);

  useEffect(() => {
    loadStatus().then((data) => {
      if (data?.refitting) {
        fittedBeforeRef.current = data.fittedAt;
        startPolling();
      }
    });
    return stopPolling;
  }, [loadStatus, startPolling]);

  const handleRefit = async () => {
    setStarting(true);
    setNotice(null);
    fittedBeforeRef.current = status?.fittedAt;
    try {
      const result = await recommenderService.refit();
      setNotice({
        severity: "info",
        text: result.started
          ? "Refit started. The current models keep serving requests until the new ones are ready."
          : "Refit is already in progress.",
      });
      setStatus((s) => (s ? { ...s, refitting: true } : s));
      startPolling();
    } catch {
      setNotice({ severity: "error", text: "Could not start refit: recommender service is unavailable." });
    } finally {
      setStarting(false);
    }
  };

  const busy = starting || Boolean(status?.refitting);

  return (
    <Paper variant="outlined" sx={recommenderPanel.paper}>
      <Box sx={recommenderPanel.header}>
        <Box>
          <Typography variant="h6">Recommendation models</Typography>
          <Typography variant="body2" color="text.secondary">
            Rebuild the models from the current catalog, reviews, orders and views.
          </Typography>
        </Box>
        <Button
          variant="contained"
          startIcon={busy ? <CircularProgress size={18} color="inherit" /> : <RefitIcon />}
          onClick={handleRefit}
          disabled={busy || unavailable || loading}
        >
          {status?.refitting ? "Refitting..." : "Refit models"}
        </Button>
      </Box>

      {loading ? (
        <CircularProgress size={24} />
      ) : unavailable ? (
        <Alert
          severity="warning"
          action={
            <Button color="inherit" size="small" onClick={() => loadStatus()}>
              Retry
            </Button>
          }
        >
          Recommender service is unavailable. Users see popular games instead of personal
          recommendations.
        </Alert>
      ) : (
        status && (
          <>
            <Box sx={recommenderPanel.stats}>
              <Box>
                <Typography variant="body2" sx={recommenderPanel.statLabel}>Last fitted</Typography>
                <Typography>{status.fittedAt ?? "—"}</Typography>
              </Box>
              <Box>
                <Typography variant="body2" sx={recommenderPanel.statLabel}>Games</Typography>
                <Typography>{status.items.toLocaleString()}</Typography>
              </Box>
              <Box>
                <Typography variant="body2" sx={recommenderPanel.statLabel}>Users</Typography>
                <Typography>{status.users.toLocaleString()}</Typography>
              </Box>
              <Box>
                <Typography variant="body2" sx={recommenderPanel.statLabel}>Interactions</Typography>
                <Typography>{status.interactions.toLocaleString()}</Typography>
              </Box>
            </Box>
            <Box sx={recommenderPanel.chips}>
              <Chip
                size="small"
                color={status.source === "db" ? "success" : "warning"}
                label={`Source: ${status.source}`}
              />
              {status.models.map((m) => (
                <Chip
                  key={m}
                  size="small"
                  variant={m === status.defaultModel ? "filled" : "outlined"}
                  color={m === status.defaultModel ? "primary" : "default"}
                  label={m}
                />
              ))}
            </Box>
            {status.source !== "db" && (
              <Alert severity="warning" sx={recommenderPanel.alert}>
                The service is not reading the shop database (REC_SOURCE={status.source}), so its
                recommendations do not match the catalog.
              </Alert>
            )}
          </>
        )
      )}

      {notice && (
        <Alert severity={notice.severity} sx={recommenderPanel.alert} onClose={() => setNotice(null)}>
          {notice.text}
        </Alert>
      )}
    </Paper>
  );
};
