
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180729280(longlong param_1,char param_2,char param_3)

{
  char cVar1;
  bool bVar2;
  uint uVar3;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  bVar2 = false;
  if (param_2 == '\0') {
code_r0x000180729362:
    if (param_3 == '\0') {
      FUN_180728970();
      bVar2 = false;
      if (*(char *)(param_1 + 0x80) == '.') {
        func_0x00018072a1d0(param_1);
        goto code_r0x000180729380;
      }
    }
    else {
code_r0x000180729380:
      bVar2 = true;
      FUN_180728970(param_1);
    }
    if ((*(char *)(param_1 + 0x80) == 'e') || (*(char *)(param_1 + 0x80) == 'E')) {
      func_0x00018072a1d0(param_1);
      bVar2 = true;
      if ((*(char *)(param_1 + 0x80) == '-') || (*(char *)(param_1 + 0x80) == '+')) {
        func_0x00018072a1d0(param_1);
      }
      FUN_1807285f0(param_1,&UNK_180770e08);
    }
    if ((*(char *)(param_1 + 0xb4) != '\0') &&
       ((*(char *)(param_1 + 0x80) == 'f' || (*(char *)(param_1 + 0x80) == 'F')))) {
      func_0x00018072a1d0(param_1);
      bVar2 = true;
    }
  }
  else {
    cVar1 = *(char *)(param_1 + 0x80);
    if ((cVar1 == 'x') || (cVar1 == 'X')) {
      func_0x00018072a1d0();
      FUN_180728730(param_1,&UNK_180770da8);
    }
    else {
      if (9 < (byte)(cVar1 - 0x30U)) goto code_r0x000180729362;
      FUN_180728a20();
      if ((byte)(*(char *)(param_1 + 0x80) - 0x30U) < 10) {
        uStack_18 = 0xf;
        uStack_20 = 0;
        uStack_30 = 0;
        FUN_180577de0(&uStack_30,&UNK_180770dd0,0x34);
        (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                  (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                   *(undefined4 *)(param_1 + 0xa0),&uStack_30);
        if (0xf < uStack_18) {
          func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
        }
        FUN_180728970(param_1);
      }
    }
  }
  uVar3 = *(byte *)(param_1 + 0x80) - 0x41;
  if ((((byte)uVar3 < 0x3a) && ((0x3ffffff43ffffffU >> ((ulonglong)uVar3 & 0x3f) & 1) != 0)) &&
     (*(char *)(param_1 + 0xbc) != '\0')) {
    uStack_18 = 0xf;
    uStack_20 = 0;
    uStack_30 = 0;
    FUN_180577de0(&uStack_30,&UNK_180770e30,0x29);
    (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
              (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
               *(undefined4 *)(param_1 + 0xa0),&uStack_30);
  }
  else {
    if (*(byte *)(param_1 + 0x80) != 0x2e) goto code_r0x0001807294ed;
    uStack_18 = 0xf;
    uStack_20 = 0;
    uStack_30 = 0;
    if (bVar2) {
      FUN_180577de0(&uStack_30,&UNK_180770e60,0x3e);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&uStack_30);
    }
    else {
      FUN_180577de0(&uStack_30,&UNK_180770ea0,0x27);
      (**(code **)(**(longlong **)(param_1 + 0x78) + 8))
                (*(longlong **)(param_1 + 0x78),*(undefined4 *)(param_1 + 0x9c),
                 *(undefined4 *)(param_1 + 0xa0),&uStack_30);
    }
  }
  if (0xf < uStack_18) {
    func_0x000180745cac(CONCAT71(uStack_2f,uStack_30));
  }
code_r0x0001807294ed:
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

