
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180656100(longlong *param_1,undefined1 *param_2)

{
  longlong lVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  longlong lVar4;
  undefined1 auStack_188 [32];
  undefined4 uStack_168;
  undefined8 *puStack_160;
  undefined4 uStack_158;
  undefined4 uStack_154;
  undefined8 uStack_150;
  undefined8 auStack_148 [3];
  ulonglong uStack_130;
  char acStack_128 [256];
  ulonglong uStack_28;
  longlong lVar5;
  
  uStack_150 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_188;
  lVar4 = 0;
  uStack_154 = 0;
  acStack_128[0] = '\0';
  func_0x000180746610(acStack_128 + 1,0,0xff);
  uStack_158 = 2;
  puStack_160 = (undefined8 *)(**(code **)(*param_1 + 0x78))(param_1,auStack_148,&uStack_158);
  if (0xf < (ulonglong)puStack_160[3]) {
    puStack_160 = (undefined8 *)*puStack_160;
  }
  uVar2 = (**(code **)(*param_1 + 0x68))(param_1);
  uVar3 = (**(code **)(*param_1 + 0x58))(param_1);
  uStack_168 = uVar2;
  _snprintf(acStack_128,0xff,&UNK_1807e4fb8,uVar3);
  if (0xf < uStack_130) {
    __3_YAXPEAX_Z(auStack_148[0]);
  }
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  if (acStack_128[0] != '\0') {
    lVar5 = -1;
    do {
      lVar4 = lVar5 + 1;
      lVar1 = lVar5 + 1;
      lVar5 = lVar4;
    } while (acStack_128[lVar1] != '\0');
  }
  FUN_180577de0(param_2,acStack_128,lVar4);
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_188);
  return;
}

