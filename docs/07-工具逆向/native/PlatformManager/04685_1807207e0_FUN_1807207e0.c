
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807207e0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined1 auStack_f8 [32];
  longlong *plStack_d8;
  undefined8 uStack_d0;
  undefined1 auStack_c8 [40];
  undefined1 uStack_a0;
  undefined7 uStack_9f;
  undefined8 uStack_90;
  ulonglong uStack_88;
  undefined1 uStack_80;
  undefined7 uStack_7f;
  undefined8 uStack_70;
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_d0 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  lVar2 = FUN_1806d5dd0(param_3);
  if (lVar2 == 0) {
    uVar3 = FUN_1805fb7b0(auStack_60,&UNK_180770890,param_2);
    uVar3 = FUN_180583260(&uStack_a0,uVar3,&UNK_180770868);
    FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar3);
    if (0xf < uStack_88) {
      func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
    }
    uStack_88 = 0xf;
    uStack_90 = 0;
    uStack_a0 = 0;
    if (0xf < uStack_48) {
      func_0x000180745cac(auStack_60[0]);
    }
  }
  else {
    FUN_18071a930(auStack_c8);
    plVar4 = (longlong *)FUN_18071b550(auStack_c8,lVar2);
    if (plVar4 != (longlong *)0x0) {
      plVar4 = (longlong *)(**(code **)(*plVar4 + 0x18))(plVar4);
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      plStack_d8 = plVar4;
      cVar1 = FUN_180723160(param_1,&uStack_80);
      if (cVar1 != '\0') {
        uStack_88 = 0xf;
        uStack_90 = 0;
        uStack_a0 = 0;
        FUN_180577f30(&uStack_a0,&uStack_80,0,0xffffffffffffffff);
        cVar1 = FUN_180722f10(param_1,plVar4,&uStack_a0);
        if (cVar1 != '\0') {
          if (*(char *)(param_1 + 0xf8) == '\0') {
            cVar1 = (**(code **)(*plVar4 + 0x38))(plVar4);
            if (cVar1 == '\0') {
              uVar3 = FUN_1805fb7b0(auStack_60,&UNK_1807708e8,param_2);
              uVar3 = FUN_180583260(&uStack_a0,uVar3,&UNK_1807708a8);
              FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                            uVar3);
              if (0xf < uStack_88) {
                func_0x000180745cac(CONCAT71(uStack_9f,uStack_a0));
              }
              uStack_88 = 0xf;
              uStack_90 = 0;
              uStack_a0 = 0;
              if (0xf < uStack_48) {
                func_0x000180745cac(auStack_60[0]);
              }
            }
            else {
              FUN_1806f58f0(plVar4,param_4);
            }
          }
          else {
            FUN_1806f57b0(plVar4,param_4);
          }
        }
      }
      if (0xf < uStack_68) {
        func_0x000180745cac(CONCAT71(uStack_7f,uStack_80));
      }
      uStack_68 = 0xf;
      uStack_70 = 0;
      uStack_80 = 0;
      if (plVar4 != (longlong *)0x0) {
        (**(code **)*plVar4)(plVar4,1);
      }
    }
    FUN_18071ae40(auStack_c8);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_f8);
  return;
}

