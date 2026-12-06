
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180740b10(undefined8 param_1,longlong param_2,uint param_3,longlong param_4,int param_5,
                  longlong param_6)

{
  int iVar1;
  longlong lVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  undefined1 auStack_208 [32];
  int iStack_1e8;
  undefined8 uStack_1d8;
  ulonglong uStack_1d0;
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined8 uStack_1b0;
  undefined4 uStack_1a8;
  undefined4 uStack_1a4;
  undefined4 uStack_1a0;
  undefined4 uStack_19c;
  undefined4 uStack_198;
  undefined4 uStack_194;
  undefined4 uStack_190;
  undefined4 uStack_18c;
  undefined4 uStack_188;
  undefined4 uStack_178;
  undefined1 auStack_174 [268];
  undefined1 uStack_68;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined4 uStack_4f;
  undefined2 uStack_4b;
  undefined1 uStack_49;
  ulonglong uStack_48;
  
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_208;
  if (((((param_2 != 0) && (param_4 != 0)) && (param_6 != 0)) &&
      ((iStack_1e8 = param_3 - 0x54, param_5 == iStack_1e8 && (0x54 < param_3)))) &&
     (lVar2 = (ulonglong)param_3 + param_2, *(longlong *)(lVar2 + -0x54) == _UNK_1807765c0)) {
    uStack_1d8 = *(undefined8 *)(lVar2 + -0x54);
    uStack_1d0 = *(ulonglong *)(lVar2 + -0x4c);
    uStack_1c8 = *(ulonglong *)(lVar2 + -0x44);
    uStack_1c0 = *(undefined8 *)(lVar2 + -0x3c);
    uStack_188 = *(undefined4 *)(lVar2 + -4);
    uVar3 = 0;
    uStack_178 = 0;
    uStack_1b8 = *(undefined8 *)(lVar2 + -0x34);
    uStack_1b0 = *(undefined8 *)(lVar2 + -0x2c);
    uStack_1a8 = *(undefined4 *)(lVar2 + -0x24);
    uStack_1a4 = *(undefined4 *)(lVar2 + -0x20);
    uStack_1a0 = *(undefined4 *)(lVar2 + -0x1c);
    uStack_19c = *(undefined4 *)(lVar2 + -0x18);
    uStack_198 = *(undefined4 *)(lVar2 + -0x14);
    uStack_194 = *(undefined4 *)(lVar2 + -0x10);
    uStack_190 = *(undefined4 *)(lVar2 + -0xc);
    uStack_18c = *(undefined4 *)(lVar2 + -8);
    func_0x000180746610(auStack_174,0,0x104);
    uStack_68 = 0;
    uStack_67 = 0;
    uStack_5f = 0;
    uStack_57 = 0;
    uStack_4f = 0;
    uStack_4b = 0;
    uStack_49 = 0;
    FUN_1807415a0(&uStack_178,param_6,0x10);
    FUN_180741640(&uStack_178,&uStack_1a4,&uStack_68,0x20);
    iVar1 = func_0x00018074660a((longlong)&uStack_1c8 + 4,&uStack_68,0x20);
    if (iVar1 == 0) {
      uVar4 = ~((int)uStack_1c8 - 1U) & uStack_1d0;
      if (uVar4 != 0) {
        do {
          FUN_1807415a0(&uStack_178,param_6,0x10);
          FUN_180741640(&uStack_178,param_2 + uVar3,param_4 + uVar3,uStack_1c8 & 0xffffffff);
          uVar3 = uVar3 + (uStack_1c8 & 0xffffffff);
        } while ((longlong)uVar3 < (longlong)uVar4);
      }
      if ((uVar3 == uVar4) && (uVar4 = uStack_1d0 - uVar3, uVar4 != 0)) {
        FUN_1807415a0(&uStack_178,param_6,0x10);
        FUN_180741640(&uStack_178,param_2 + uVar3,param_4 + uVar3,uVar4 & 0xffffffff);
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_208);
  return;
}

