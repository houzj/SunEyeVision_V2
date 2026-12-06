
undefined8 FUN_18012d4a0(longlong param_1,longlong param_2,float *param_3)

{
  undefined8 uVar1;
  char cVar2;
  longlong lVar3;
  float fVar4;
  uint uVar5;
  uint uVar6;
  longlong local_res8;
  
  local_res8 = param_1;
  cVar2 = FUN_18012c6f0();
  if (cVar2 != '\0') {
    local_res8 = 0;
    fVar4 = (float)strtof(param_2,&local_res8);
    uVar1 = DAT_18023a7b0;
    *param_3 = fVar4;
    uVar5 = (uint)uVar1;
    uVar6 = (uint)((ulonglong)uVar1 >> 0x20);
    if ((float)(double)CONCAT44((uint)((ulonglong)(double)fVar4 >> 0x20) & uVar6,
                                SUB84((double)fVar4,0) & uVar5) !=
        (float)(double)CONCAT44((uint)((ulonglong)DAT_18023a778 >> 0x20) & uVar6,
                                (uint)DAT_18023a778 & uVar5)) {
      if ((float)(double)CONCAT44((uint)((ulonglong)(double)(fVar4 - 0.0) >> 0x20) & uVar6,
                                  SUB84((double)(fVar4 - 0.0),0) & uVar5) < DAT_18023a698) {
        lVar3 = -1;
        do {
          lVar3 = lVar3 + 1;
        } while (*(char *)(param_2 + lVar3) != '\0');
        if (lVar3 + param_2 != local_res8) {
          return 0xe0000001;
        }
      }
      return 0;
    }
  }
  return 0xe0000001;
}

