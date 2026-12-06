
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */
/* WARNING: Restarted to delay deadcode elimination for space: register */

char * FUN_1801afa10(float param_1,char *param_2)

{
  int iVar1;
  int *piVar2;
  double dVar3;
  undefined4 local_48;
  undefined4 uStack_44;
  
  local_48 = 0;
  dVar3 = *(double *)_Inf_exref;
  if ((double)param_1 == dVar3) {
    builtin_strncpy(param_2,"inf",4);
    return param_2;
  }
  if ((double)param_1 !=
      (double)CONCAT44((uint)((ulonglong)dVar3 >> 0x20) ^ _UNK_18023a7c4,
                       SUB84(dVar3,0) ^ _DAT_18023a7c0)) {
    iVar1 = _isnan((double)param_1);
    if (iVar1 == 0) {
      _snprintf(param_2,0x18,"%.*g");
      piVar2 = _errno();
      *piVar2 = 0;
      dVar3 = strtod(param_2,(char **)&local_48);
      if ((((*param_2 == '\0') || (*(char *)CONCAT44(uStack_44,local_48) != '\0')) ||
          (piVar2 = _errno(), *piVar2 != 0)) || ((float)dVar3 != param_1)) {
        _snprintf(param_2,0x18,"%.*g");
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

