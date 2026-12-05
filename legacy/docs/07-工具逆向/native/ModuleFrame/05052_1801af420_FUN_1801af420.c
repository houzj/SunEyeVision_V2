
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Restarted to delay deadcode elimination for space: register */

char * FUN_1801af420(double param_1,char *param_2)

{
  int iVar1;
  double dVar2;
  
  dVar2 = *(double *)_Inf_exref;
  if (param_1 == dVar2) {
    builtin_strncpy(param_2,"inf",4);
    return param_2;
  }
  if (param_1 !=
      (double)CONCAT44((uint)((ulonglong)dVar2 >> 0x20) ^ _UNK_18023a7c4,
                       SUB84(dVar2,0) ^ _DAT_18023a7c0)) {
    iVar1 = _isnan(param_1);
    if (iVar1 == 0) {
      _snprintf(param_2,0x20,"%.*g");
      dVar2 = strtod(param_2,(char **)0x0);
      if (dVar2 != param_1) {
        _snprintf(param_2,0x20,"%.*g");
      }
      FUN_1801af360(param_2);
      return param_2;
    }
    builtin_strncpy(param_2,"nan",4);
    return param_2;
  }
  *(undefined4 *)param_2 = DAT_18020d264;
  param_2[4] = DAT_18020d268;
  return param_2;
}

