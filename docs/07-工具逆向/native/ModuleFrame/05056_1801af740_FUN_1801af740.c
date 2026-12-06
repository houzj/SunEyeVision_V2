
char * FUN_1801af740(uint param_1,char *param_2)

{
  longlong lVar1;
  int iVar2;
  ulonglong uVar3;
  char *pcVar4;
  
  uVar3 = (ulonglong)param_1;
  if (param_1 < 1000000000) {
    if (param_1 < 100) {
      if (param_1 < 10) {
        *param_2 = (char)param_1 + '0';
        param_2[1] = '\0';
        return param_2 + 1;
      }
      goto LAB_1801af8bb;
    }
    if (9999 < param_1) {
      if (999999 < param_1) {
        if (99999999 < param_1) {
          iVar2 = (int)(uVar3 / 100000000);
          pcVar4 = param_2 + 1;
          *param_2 = (char)(uVar3 / 100000000) + '0';
          goto LAB_1801af834;
        }
        if (9999999 < param_1) goto LAB_1801af83d;
        iVar2 = (int)(uVar3 / 1000000);
        pcVar4 = param_2 + 1;
        *param_2 = (char)(uVar3 / 1000000) + '0';
        goto LAB_1801af85f;
      }
      if (99999 < param_1) goto LAB_1801af868;
      iVar2 = (int)((ulonglong)param_1 / 10000);
      pcVar4 = param_2 + 1;
      *param_2 = (char)((ulonglong)param_1 / 10000) + '0';
      goto LAB_1801af88a;
    }
    if (999 < param_1) goto LAB_1801af893;
    iVar2 = (int)((ulonglong)param_1 / 100);
    pcVar4 = param_2 + 1;
    *param_2 = (char)((ulonglong)param_1 / 100) + '0';
  }
  else {
    iVar2 = (int)(uVar3 / 100000000);
    pcVar4 = param_2 + 2;
    lVar1 = (uVar3 / 100000000) * 2;
    *param_2 = (&DAT_180212480)[lVar1];
    param_2[1] = "0010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [lVar1];
LAB_1801af834:
    uVar3 = (ulonglong)(param_1 + iVar2 * -100000000);
    param_2 = pcVar4;
LAB_1801af83d:
    param_1 = (uint)uVar3;
    iVar2 = (int)(uVar3 / 1000000);
    pcVar4 = param_2 + 2;
    lVar1 = (uVar3 / 1000000) * 2;
    *param_2 = (&DAT_180212480)[lVar1];
    param_2[1] = "0010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [lVar1];
LAB_1801af85f:
    uVar3 = (ulonglong)(param_1 + iVar2 * -1000000);
    param_2 = pcVar4;
LAB_1801af868:
    param_1 = (uint)uVar3;
    iVar2 = (int)(uVar3 / 10000);
    pcVar4 = param_2 + 2;
    lVar1 = (uVar3 / 10000) * 2;
    *param_2 = (&DAT_180212480)[lVar1];
    param_2[1] = "0010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [lVar1];
LAB_1801af88a:
    uVar3 = (ulonglong)(param_1 + iVar2 * -10000);
    param_2 = pcVar4;
LAB_1801af893:
    param_1 = (uint)uVar3;
    iVar2 = (int)(uVar3 / 100);
    pcVar4 = param_2 + 2;
    lVar1 = (uVar3 / 100) * 2;
    *param_2 = (&DAT_180212480)[lVar1];
    param_2[1] = "0010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
                 [lVar1];
  }
  param_1 = param_1 + iVar2 * -100;
  param_2 = pcVar4;
LAB_1801af8bb:
  *param_2 = (&DAT_180212480)[(longlong)(int)param_1 * 2];
  param_2[1] = "0010203040506070809101112131415161718192021222324252627282930313233343536373839404142434445464748495051525354555657585960616263646566676869707172737475767778798081828384858687888990919293949596979899"
               [(longlong)(int)param_1 * 2];
  param_2[2] = '\0';
  return param_2 + 2;
}

