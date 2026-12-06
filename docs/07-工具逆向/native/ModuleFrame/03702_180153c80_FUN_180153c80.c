
undefined4 *
FUN_180153c80(undefined4 *param_1,undefined8 *param_2,undefined8 param_3,longlong param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  void *_Src;
  size_t _Size;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  ulonglong uVar6;
  
  *param_1 = 0;
  param_1[1] = *(undefined4 *)(param_4 + 0x10);
  *(undefined8 *)(param_1 + 2) = *(undefined8 *)(param_4 + 0x18);
  *(undefined8 *)(param_1 + 4) = *(undefined8 *)(param_4 + 0x20);
  *(undefined8 *)(param_1 + 10) = 0;
  *(undefined ***)(param_1 + 6) =
       fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  *(undefined4 **)(param_1 + 8) = param_1 + 0xe;
  *(undefined8 *)(param_1 + 0xc) = 0xb0;
  uVar3 = *(undefined4 *)(param_4 + 0x3c);
  uVar4 = *(undefined4 *)(param_4 + 0x40);
  uVar5 = *(undefined4 *)(param_4 + 0x44);
  param_1[0x3a] = *(undefined4 *)(param_4 + 0x38);
  param_1[0x3b] = uVar3;
  param_1[0x3c] = uVar4;
  param_1[0x3d] = uVar5;
  *(undefined8 *)(param_1 + 0x3e) = *(undefined8 *)(param_4 + 0x48);
  puVar1 = (undefined8 *)(param_1 + 0x40);
  *puVar1 = 0;
  *(undefined8 *)(param_1 + 0x42) = 0;
  if (puVar1 != param_2) {
    *(undefined8 *)(param_1 + 0x42) = param_2[1];
    param_2[1] = 0;
    uVar2 = *puVar1;
    *puVar1 = *param_2;
    *param_2 = uVar2;
  }
  _Src = *(void **)(param_4 + 0x50);
  _Size = *(size_t *)(param_4 + 0x58);
  uVar6 = (longlong)_Src + (*(longlong *)(param_1 + 10) - (longlong)_Src) + _Size;
  if (*(ulonglong *)(param_1 + 0xc) < uVar6) {
    (*(code *)**(undefined8 **)(param_1 + 6))(param_1 + 6,uVar6,param_2,param_4,0xfffffffffffffffe);
  }
  memmove((void *)(*(longlong *)(param_1 + 8) + *(longlong *)(param_1 + 10)),_Src,_Size);
  *(ulonglong *)(param_1 + 10) = uVar6;
  return param_1;
}

