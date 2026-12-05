
void FUN_1806c8610(longlong param_1)

{
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  undefined4 uStack_10;
  
  uStack_28 = (undefined4)(*(longlong *)(param_1 + 0xe0) - *(longlong *)(param_1 + 0xd8) >> 3);
  uStack_24 = (undefined4)(*(longlong *)(param_1 + 0xf8) - *(longlong *)(param_1 + 0xf0) >> 3);
  uStack_20 = (undefined4)(*(longlong *)(param_1 + 0x110) - *(longlong *)(param_1 + 0x108) >> 3);
  uStack_1c = (undefined4)(*(longlong *)(param_1 + 0x128) - *(longlong *)(param_1 + 0x120) >> 3);
  uStack_18 = (undefined4)(*(longlong *)(param_1 + 0x1e8) - *(longlong *)(param_1 + 0x1e0) >> 3);
  uStack_14 = (undefined4)(*(longlong *)(param_1 + 0x200) - *(longlong *)(param_1 + 0x1f8) >> 3);
  uStack_10 = (undefined4)(*(longlong *)(param_1 + 0x218) - *(longlong *)(param_1 + 0x210) >> 4);
  FUN_1806e40c0(param_1 + 0x1c8,&uStack_28);
  return;
}

