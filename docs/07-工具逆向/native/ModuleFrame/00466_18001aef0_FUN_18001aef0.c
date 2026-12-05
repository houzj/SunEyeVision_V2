
char * FUN_18001aef0(longlong param_1,uint param_2,int param_3,undefined8 *param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  uint uVar3;
  uint uVar4;
  char *pcVar5;
  
  pcVar5 = (char *)(param_3 + param_1);
  uVar2 = (ulonglong)param_2;
  while (99 < param_2) {
    pcVar5 = pcVar5 + -1;
    uVar1 = uVar2 / 100;
    param_2 = (uint)uVar1;
    uVar4 = ((int)uVar2 + param_2 * -100) * 2;
    *pcVar5 = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
              [uVar4 + 1];
    uVar3 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar3;
    if (uVar3 == (uVar3 / 3) * 3) {
      pcVar5 = pcVar5 + -param_4[1];
      memmove(pcVar5,(void *)*param_4,param_4[1]);
    }
    pcVar5 = pcVar5 + -1;
    *pcVar5 = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
              [uVar4];
    uVar4 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar4;
    uVar2 = uVar1;
    if (uVar4 == (uVar4 / 3) * 3) {
      pcVar5 = pcVar5 + -param_4[1];
      memmove(pcVar5,(void *)*param_4,param_4[1]);
    }
  }
  if (param_2 < 10) {
    pcVar5[-1] = (char)param_2 + '0';
  }
  else {
    pcVar5 = pcVar5 + -1;
    *pcVar5 = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
              [param_2 * 2 + 1];
    uVar4 = *(int *)(param_4 + 2) + 1;
    *(uint *)(param_4 + 2) = uVar4;
    if (uVar4 == (uVar4 / 3) * 3) {
      pcVar5 = pcVar5 + -param_4[1];
      memmove(pcVar5,(void *)*param_4,param_4[1]);
    }
    pcVar5[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [param_2 * 2];
  }
  return (char *)(param_3 + param_1);
}

