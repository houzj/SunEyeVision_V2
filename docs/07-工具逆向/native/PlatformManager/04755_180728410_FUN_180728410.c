
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180728410(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  undefined8 ***pppuVar2;
  undefined1 auStack_78 [32];
  char *pcStack_58;
  longlong lStack_50;
  undefined8 **appuStack_48 [2];
  int iStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  strtod(param_1,&pcStack_58);
  if (param_2 != (longlong *)0x0) {
    *param_2 = (longlong)pcStack_58;
  }
  if (*pcStack_58 == '.') {
    FUN_1807281a0(appuStack_48,param_1);
    pppuVar2 = appuStack_48;
    if (0xf < uStack_30) {
      pppuVar2 = (undefined8 ***)appuStack_48[0];
    }
    strtod(pppuVar2,&lStack_50);
    if (((longlong)pcStack_58 - param_1 < lStack_50 - (longlong)pppuVar2) &&
       (param_2 != (longlong *)0x0)) {
      lVar1 = -1;
      do {
        lVar1 = lVar1 + 1;
      } while (*(char *)(param_1 + lVar1) != '\0');
      *param_2 = ((param_1 - (iStack_38 - (int)lVar1)) - (longlong)pppuVar2) + lStack_50;
    }
    if (0xf < uStack_30) {
      func_0x000180745cac(appuStack_48[0]);
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
}

