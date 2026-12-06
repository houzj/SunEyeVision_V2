
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1801d68e0(double param_1)

{
  if (_DAT_180217e30 < param_1) {
    return (ulonglong)*(uint *)_FInf_exref;
  }
  if (param_1 < DAT_180217e38) {
    return CONCAT44(_UNK_18020ecb4,*(uint *)_FInf_exref ^ _DAT_18020ecb0);
  }
  return (ulonglong)(uint)(float)param_1;
}

