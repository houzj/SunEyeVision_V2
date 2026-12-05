
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 * FUN_180700de0(double param_1,undefined4 *param_2)

{
  int iVar1;
  double dVar2;
  
  dVar2 = *(double *)_Inf_exref;
  if (param_1 == dVar2) {
    *param_2 = 0x666e69;
    return param_2;
  }
  if (param_1 !=
      (double)CONCAT44((uint)((ulonglong)dVar2 >> 0x20) ^ _UNK_1807ee894,
                       SUB84(dVar2,0) ^ _UNK_1807ee890)) {
    iVar1 = _isnan(param_1);
    if (iVar1 == 0) {
      _snprintf(param_2,0x20,&UNK_18076b618,0xf,param_1);
      dVar2 = (double)strtod(param_2,0);
      if (dVar2 != param_1) {
        _snprintf(param_2,0x20,&UNK_18076b618,0x11,param_1);
      }
      FUN_180700d20(param_2);
      return param_2;
    }
    *param_2 = 0x6e616e;
    return param_2;
  }
  *param_2 = _UNK_180765fd4;
  *(undefined1 *)(param_2 + 1) = UNK_180765fd8;
  return param_2;
}

