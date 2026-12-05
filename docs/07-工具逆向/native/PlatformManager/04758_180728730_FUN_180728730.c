
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180728730(longlong param_1,char *param_2)

{
  uint uVar1;
  char cVar2;
  longlong lVar3;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  cVar2 = *(char *)(param_1 + 0x80);
  if ((((byte)(cVar2 - 0x30U) < 10) || ((byte)(cVar2 + 0x9fU) < 6)) || ((byte)(cVar2 + 0xbfU) < 6))
  {
    do {
      if (cVar2 == '\n') {
        *(int *)(param_1 + 0x9c) = *(int *)(param_1 + 0x9c) + 1;
        *(undefined4 *)(param_1 + 0xa0) = 0;
      }
      else if (cVar2 == '\t') {
        uVar1 = *(uint *)(param_1 + 0xa0) & 0x80000007;
        if ((int)uVar1 < 0) {
          uVar1 = (uVar1 - 1 | 0xfffffff8) + 1;
        }
        *(uint *)(param_1 + 0xa0) = (*(uint *)(param_1 + 0xa0) - uVar1) + 8;
      }
      else {
        *(int *)(param_1 + 0xa0) = *(int *)(param_1 + 0xa0) + 1;
      }
      *(int *)(param_1 + 0x94) = *(int *)(param_1 + 0x94) + 1;
      if (*(int *)(param_1 + 0x94) < *(int *)(param_1 + 0x90)) {
        *(undefined1 *)(param_1 + 0x80) =
             *(undefined1 *)((longlong)*(int *)(param_1 + 0x94) + *(longlong *)(param_1 + 0x88));
      }
      else {
        FUN_18072a8e0(param_1);
      }
      cVar2 = *(char *)(param_1 + 0x80);
    } while ((((byte)(cVar2 - 0x30U) < 10) || ((byte)(cVar2 + 0x9fU) < 6)) ||
            ((byte)(cVar2 + 0xbfU) < 6));
  }
  else {
    uStack_18 = 0xf;
    lVar3 = 0;
    uStack_20 = 0;
    uStack_30 = 0;
    if (*param_2 != '\0') {
      lVar3 = -1;
      do {
        lVar3 = lVar3 + 1;
      } while (param_2[lVar3] != '\0');
    }
    FUN_180577de0(&uStack_30,param_2,lVar3);
    (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
              (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
               *(undefined4 *)(param_1 + 0xa0),&uStack_30);
    if (0xf < uStack_18) {
      func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

