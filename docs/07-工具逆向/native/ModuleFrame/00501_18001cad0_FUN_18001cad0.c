
char * FUN_18001cad0(longlong param_1,ulonglong param_2,int param_3,undefined8 *param_4)

{
  undefined1 auVar1 [16];
  uint uVar2;
  uint uVar3;
  longlong lVar4;
  char *pcVar5;
  int iVar6;
  
  pcVar5 = (char *)(param_3 + param_1);
  while (iVar6 = (int)param_2, 99 < param_2) {
    pcVar5 = pcVar5 + -1;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = param_2;
    lVar4 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar1,8);
    param_2 = (param_2 - lVar4 >> 1) + lVar4 >> 6;
    uVar3 = (iVar6 + (int)param_2 * -100) * 2;
    *pcVar5 = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
              [uVar3 + 1];
    uVar2 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar2;
    if (uVar2 == (uVar2 / 3) * 3) {
      pcVar5 = pcVar5 + -param_4[1];
      memmove(pcVar5,(void *)*param_4,param_4[1]);
    }
    pcVar5 = pcVar5 + -1;
    *pcVar5 = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
              [uVar3];
    uVar3 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar3;
    if (uVar3 == (uVar3 / 3) * 3) {
      pcVar5 = pcVar5 + -param_4[1];
      memmove(pcVar5,(void *)*param_4,param_4[1]);
    }
  }
  if (param_2 < 10) {
    pcVar5[-1] = (char)param_2 + '0';
  }
  else {
    uVar3 = iVar6 * 2;
    pcVar5 = pcVar5 + -1;
    *pcVar5 = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
              [uVar3 + 1];
    uVar2 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar2;
    if (uVar2 == (uVar2 / 3) * 3) {
      pcVar5 = pcVar5 + -param_4[1];
      memmove(pcVar5,(void *)*param_4,param_4[1]);
    }
    pcVar5[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar3];
  }
  return (char *)(param_3 + param_1);
}

