
undefined8 FUN_18012d570(undefined8 param_1,char *param_2,double *param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  double dVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  char *local_res8;
  
  local_res8 = (char *)0x0;
  dVar3 = strtod(param_2,&local_res8);
  uVar4 = (uint)DAT_18023a778;
  uVar1 = (ulonglong)DAT_18023a778 >> 0x20;
  uVar5 = (uint)DAT_18023a7b0;
  uVar6 = (uint)((ulonglong)DAT_18023a7b0 >> 0x20);
  *param_3 = dVar3;
  if ((double)CONCAT44((uint)((ulonglong)dVar3 >> 0x20) & uVar6,SUB84(dVar3,0) & uVar5) ==
      (double)(float)(double)CONCAT44((uint)uVar1 & uVar6,uVar4 & uVar5)) {
    return 0xe0000001;
  }
  if ((double)CONCAT44((uint)((ulonglong)(dVar3 - 0.0) >> 0x20) & uVar6,SUB84(dVar3 - 0.0,0) & uVar5
                      ) < DAT_18023a6a0) {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (param_2[lVar2] != '\0');
    if (param_2 + lVar2 != local_res8) {
      return 0xe0000001;
    }
  }
  return 0;
}

