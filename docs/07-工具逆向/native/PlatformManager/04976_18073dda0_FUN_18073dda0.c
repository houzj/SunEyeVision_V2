
void FUN_18073dda0(longlong param_1)

{
  ushort uVar1;
  longlong lVar2;
  
  *(int *)(param_1 + 0x58) = *(int *)(param_1 + 0x44) * 2;
  *(undefined2 *)(*(longlong *)(param_1 + 0x68) + (ulonglong)(*(int *)(param_1 + 0x74) - 1) * 2) = 0
  ;
  func_0x000180746610(*(undefined8 *)(param_1 + 0x68),0,
                      (ulonglong)(*(int *)(param_1 + 0x74) - 1) * 2);
  lVar2 = (longlong)*(int *)(param_1 + 0xac);
  *(uint *)(param_1 + 0xa8) = (uint)*(ushort *)(&UNK_180775812 + lVar2 * 0x10);
  *(uint *)(param_1 + 0xb4) = (uint)*(ushort *)(&UNK_180775810 + lVar2 * 0x10);
  *(uint *)(param_1 + 0xb8) = (uint)*(ushort *)(&UNK_180775814 + lVar2 * 0x10);
  uVar1 = *(ushort *)(&UNK_180775816 + lVar2 * 0x10);
  *(undefined8 *)(param_1 + 0x90) = 0;
  *(undefined4 *)(param_1 + 0x84) = 0;
  *(undefined4 *)(param_1 + 0x9c) = 0;
  *(undefined4 *)(param_1 + 0x170c) = 0;
  *(uint *)(param_1 + 0xa4) = (uint)uVar1;
  *(undefined4 *)(param_1 + 0xa0) = 2;
  *(undefined4 *)(param_1 + 0x88) = 2;
  *(undefined4 *)(param_1 + 0x70) = 0;
  return;
}

