
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

char * FUN_1807013d0(float param_1,char *param_2)

{
  double dVar1;
  double dVar2;
  int iVar3;
  undefined4 *puVar4;
  int *piVar5;
  undefined4 uStack_48;
  undefined4 uStack_44;
  
  uStack_48 = 0;
  dVar1 = *(double *)_Inf_exref;
  if ((double)param_1 == dVar1) {
    builtin_strncpy(param_2,"inf",4);
    return param_2;
  }
  dVar2 = (double)param_1;
  if (dVar2 != (double)CONCAT44((uint)((ulonglong)dVar1 >> 0x20) ^ _UNK_1807ee894,
                                SUB84(dVar1,0) ^ _UNK_1807ee890)) {
    iVar3 = _isnan(SUB84(dVar2,0));
    if (iVar3 == 0) {
      _snprintf(param_2,0x18,&UNK_18076b618,6,dVar2);
      puVar4 = (undefined4 *)_errno();
      *puVar4 = 0;
      dVar1 = (double)strtod(param_2,&uStack_48);
      if ((((*param_2 == '\0') || (*(char *)CONCAT44(uStack_44,uStack_48) != '\0')) ||
          (piVar5 = (int *)_errno(), *piVar5 != 0)) || ((float)dVar1 != param_1)) {
        _snprintf(param_2,0x18,&UNK_18076b618,8,dVar2);
      }
      FUN_180700d20(param_2);
      return param_2;
    }
    builtin_strncpy(param_2,"nan",4);
    return param_2;
  }
  *(undefined4 *)param_2 = _UNK_180765fd4;
  param_2[4] = UNK_180765fd8;
  return param_2;
}

