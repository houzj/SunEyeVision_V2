
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

short * FUN_18014e000(short *param_1,uint param_2,int param_3)

{
  char cVar1;
  uint uVar2;
  char *pcVar3;
  ulonglong uVar4;
  longlong lVar5;
  char *pcVar6;
  short *psVar7;
  char *pcVar8;
  char local_28 [16];
  ulonglong local_18;
  
  pcVar6 = local_28;
  local_18 = DAT_1802a6230 ^ (ulonglong)local_28;
  pcVar8 = local_28 + param_3;
  pcVar3 = pcVar8;
  uVar4 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar4 / 100);
    uVar2 = ((int)uVar4 + param_2 * -100) * 2;
    pcVar3[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar2 + 1];
    pcVar3[-2] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [uVar2];
    pcVar3 = pcVar3 + -2;
    uVar4 = uVar4 / 100;
  }
  if (param_2 < 10) {
    pcVar3[-1] = (char)param_2 + '0';
  }
  else {
    pcVar3[-1] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [param_2 * 2 + 1];
    pcVar3[-2] = "00010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [param_2 * 2];
  }
  lVar5 = (longlong)pcVar8 - (longlong)local_28;
  if (pcVar8 < local_28) {
    lVar5 = 0;
  }
  if (lVar5 != 0) {
    psVar7 = param_1;
    do {
      cVar1 = *pcVar6;
      pcVar6 = pcVar6 + 1;
      param_1 = psVar7 + 1;
      *psVar7 = (short)cVar1;
      psVar7 = param_1;
    } while ((longlong)pcVar6 - (longlong)local_28 != lVar5);
  }
  return param_1;
}

