
/* WARNING: Removing unreachable block (ram,0x00018015d279) */

longlong FUN_18015d250(undefined8 *param_1,undefined8 param_2,undefined8 param_3,longlong param_4)

{
  short *psVar1;
  undefined8 *puVar2;
  longlong lVar3;
  short *psVar4;
  
  if ((param_4 != 0) && (param_1[2] != 0)) {
    puVar2 = param_1;
    if (7 < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    psVar4 = (short *)((longlong)puVar2 + (param_1[2] + -1) * 2);
    while( true ) {
      if (param_4 != 0) {
        psVar1 = &DAT_18021da10;
        lVar3 = param_4;
        do {
          if (*psVar1 == *psVar4) {
            if (7 < (ulonglong)param_1[3]) {
              param_1 = (undefined8 *)*param_1;
            }
            return (longlong)psVar4 - (longlong)param_1 >> 1;
          }
          psVar1 = psVar1 + 1;
          lVar3 = lVar3 + -1;
        } while (lVar3 != 0);
      }
      psVar1 = (short *)FUN_18003ee00(param_1);
      if (psVar4 == psVar1) break;
      psVar4 = psVar4 + -1;
    }
  }
  return -1;
}

