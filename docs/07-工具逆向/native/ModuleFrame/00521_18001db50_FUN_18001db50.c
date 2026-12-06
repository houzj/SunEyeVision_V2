
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined * FUN_18001db50(void)

{
  if ((DAT_1802b2218 & 1) == 0) {
    DAT_1802b2218 = DAT_1802b2218 | 1;
    DAT_1802b2238 = 0;
    _DAT_1802b2270 = 0;
    _DAT_1802b2230 = 1;
    DAT_1802b2240 = 0;
    uRam00000001802b2248 = 0;
    DAT_1802b2250 = 0;
    uRam00000001802b2258 = 0;
    DAT_1802b2260 = 0;
    uRam00000001802b2268 = 0;
    atexit(thunk_FUN_18001da80);
  }
  return &DAT_1802b2230;
}

