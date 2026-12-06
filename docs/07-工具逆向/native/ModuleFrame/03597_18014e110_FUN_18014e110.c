
short * FUN_18014e110(longlong param_1,uint param_2,int param_3,undefined8 *param_4)

{
  short *psVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  uint uVar5;
  short *psVar6;
  
  psVar1 = (short *)(param_1 + (longlong)param_3 * 2);
  psVar6 = psVar1;
  uVar3 = (ulonglong)param_2;
  while (99 < param_2) {
    psVar6 = psVar6 + -1;
    uVar2 = uVar3 / 100;
    param_2 = (uint)uVar2;
    uVar5 = ((int)uVar3 + param_2 * -100) * 2;
    *psVar6 = (short)"00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                     [uVar5 + 1];
    uVar4 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar4;
    if (uVar4 == (uVar4 / 3) * 3) {
      psVar6 = psVar6 + -param_4[1];
      memmove(psVar6,(void *)*param_4,(param_4[1] * 2 >> 1) * 2);
    }
    psVar6 = psVar6 + -1;
    *psVar6 = (short)"00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                     [uVar5];
    uVar5 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar5;
    uVar3 = uVar2;
    if (uVar5 == (uVar5 / 3) * 3) {
      psVar6 = psVar6 + -param_4[1];
      memmove(psVar6,(void *)*param_4,(param_4[1] * 2 >> 1) * 2);
    }
  }
  if (param_2 < 10) {
    psVar6[-1] = (short)param_2 + 0x30;
  }
  else {
    psVar6 = psVar6 + -1;
    *psVar6 = (short)"00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                     [param_2 * 2 + 1];
    uVar5 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar5;
    if (uVar5 == (uVar5 / 3) * 3) {
      psVar6 = psVar6 + -param_4[1];
      memmove(psVar6,(void *)*param_4,(param_4[1] * 2 >> 1) * 2);
    }
    psVar6[-1] = (short)"00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                        [param_2 * 2];
  }
  return psVar1;
}

