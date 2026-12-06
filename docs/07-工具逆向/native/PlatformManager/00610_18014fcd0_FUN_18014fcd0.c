
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18014fcd0(longlong param_1,longlong param_2)

{
  longlong lVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  ushort uVar5;
  int iVar6;
  uint uVar7;
  
  uVar4 = _UNK_1807c496c;
  uVar3 = _UNK_1807c4968;
  uVar2 = _UNK_1807c4964;
  lVar1 = param_2 + 0x68;
  *(undefined4 *)(param_2 + 0xe8) = _UNK_1807c4960;
  *(undefined4 *)(param_2 + 0xec) = uVar2;
  *(undefined4 *)(param_2 + 0xf0) = uVar3;
  *(undefined4 *)(param_2 + 0xf4) = uVar4;
  func_0x000180746610(param_2 + 0x88,0,0x20);
  iVar6 = RegisterWaitForSingleObject
                    (param_2 + 0xf8,*(undefined8 *)(param_2 + 0xd8),FUN_18014fc60,lVar1,0xffffffff,
                     0xc);
  if (iVar6 == 0) {
    *(undefined8 *)(param_2 + 0xf8) = 0;
    iVar6 = GetLastError();
    if (iVar6 < 1) {
      uVar7 = GetLastError();
    }
    else {
      uVar5 = GetLastError();
      uVar7 = uVar5 | 0x80070000;
    }
    *(undefined8 *)(param_2 + 0xb0) = 0;
    *(longlong *)(param_2 + 0x88) = (longlong)(int)uVar7;
    if (*(longlong *)(param_1 + 0x50) == 0) {
      *(longlong *)(param_2 + 0xb0) = lVar1;
    }
    else {
      *(undefined8 *)(param_2 + 0xb0) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
      *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar1;
    }
    *(longlong *)(param_1 + 0x50) = lVar1;
  }
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000;
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
  return;
}

