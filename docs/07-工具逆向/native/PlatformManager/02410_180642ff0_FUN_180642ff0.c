
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180642ff0(char *param_1,longlong param_2)

{
  int iVar1;
  undefined1 *puVar2;
  undefined1 auStack_98 [48];
  int aiStack_68 [2];
  undefined1 auStack_60 [16];
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  undefined1 uStack_38;
  undefined7 uStack_37;
  undefined8 uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if ((param_2 != 0) &&
     (((*param_1 != '\0' || (Sleep(1), *param_1 != '\0')) && (param_1[1] == '\0')))) {
    uStack_20 = 0xf;
    uStack_28 = 0;
    uStack_38 = 0;
    FUN_180577de0(&uStack_38,&UNK_1807e3ef8,0xe);
    puVar2 = &uStack_38;
    if (0xf < uStack_20) {
      puVar2 = (undefined1 *)CONCAT71(uStack_37,uStack_38);
    }
    iVar1 = FUN_180642cf0(param_1,puVar2,param_2);
    if (iVar1 != 0) {
      aiStack_68[0] = iVar1;
      func_0x0001807464e2(aiStack_68,&UNK_18084e2c8);
    }
    LOCK();
    *(undefined4 *)(*(longlong *)(param_1 + 8) + 0x40) = 2;
    UNLOCK();
    uStack_48 = 0xf;
    uStack_50 = 0;
    auStack_60[0] = 0;
    FUN_180577de0(auStack_60,&UNK_1807e4028,0x21);
    FUN_1806412a0(*(undefined8 *)(param_1 + 8),auStack_60);
    if (0xf < uStack_20) {
      __3_YAXPEAX_Z(CONCAT71(uStack_37,uStack_38));
    }
    param_1[1] = '\x01';
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

