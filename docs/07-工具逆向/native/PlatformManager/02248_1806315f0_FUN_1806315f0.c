
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806315f0(longlong param_1,undefined4 *param_2)

{
  longlong lVar1;
  char cVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  undefined4 *puStack_160;
  undefined4 uStack_158;
  undefined4 uStack_150;
  undefined4 uStack_148;
  undefined4 *puStack_140;
  undefined4 uStack_138;
  longlong lStack_128;
  undefined8 uStack_120;
  undefined4 uStack_118;
  ulonglong uStack_18;
  
  uStack_120 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  uStack_118._0_1_ = 0;
  func_0x000180746610((undefined1 *)((longlong)&uStack_118 + 1),0,0xff);
  if (&stack0x00000000 == (undefined1 *)0x118) {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_168 = 0x1042;
      FUN_18057a4b0(uVar4,4,&UNK_1807e0088,&UNK_1807e00c0);
    }
  }
  else {
    puStack_140 = param_2 + 0x46;
    puStack_160 = param_2 + 1;
    uStack_138 = param_2[0x45];
    uStack_148 = param_2[0x44];
    uStack_150 = param_2[0x43];
    uStack_158 = param_2[0x42];
    uStack_168 = *param_2;
    _snprintf(&uStack_118,0xff,&UNK_1807dfa98,0x80f);
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    if ((lRam0000000180879480 == 0) || (*(char *)(lRam0000000180879480 + 0x170) == '\0')) {
      lVar1 = param_1 + 0x7fc58;
      lStack_128 = lVar1;
      FUN_180742ce0(lVar1);
      if (*(longlong *)(param_1 + 0x7fc48) == 0) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          uStack_168 = 0x1062;
          FUN_18057a4b0(uVar4,4,&UNK_1807e01c8,&UNK_1807e00c0);
        }
        FUN_180742da0(lVar1);
      }
      else {
        cVar2 = FUN_18057a5b0(2);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          puStack_160 = &uStack_118;
          uStack_168 = 0x1068;
          FUN_18057a4b0(uVar4,2,&UNK_1807e0198,&UNK_1807e00c0);
        }
        uVar3 = (**(code **)(param_1 + 0x7fc48))
                          (&uStack_118,0x100,*(undefined8 *)(param_1 + 0x7fc50));
        cVar2 = FUN_18057a5b0(2);
        if (cVar2 != '\0') {
          uVar4 = FUN_18057a310();
          puStack_160 = (undefined4 *)CONCAT44(puStack_160._4_4_,uVar3);
          uStack_168 = 0x106f;
          FUN_18057a4b0(uVar4,2,&UNK_1807e0168,&UNK_1807e00c0);
        }
        FUN_180742da0(lVar1);
      }
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_188);
  return;
}

