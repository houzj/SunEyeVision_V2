
longlong FUN_180104120(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  void *_Src;
  undefined8 uVar3;
  longlong lVar4;
  void *_Dst;
  longlong lVar5;
  longlong lVar6;
  
  if (param_2 == 0) {
    param_2 = param_1[1];
  }
  lVar1 = (**(code **)(*param_1 + 0x30))();
  uVar3 = 0;
  if (lVar1 == 0) {
    uVar3 = FUN_1801022b0(param_1 + 3);
  }
  lVar2 = FUN_180106580(param_2,param_2 + 0x108);
  FUN_180101fb0(lVar2 + 0x18,uVar3);
  for (lVar1 = param_1[0xe]; lVar1 != 0; lVar1 = *(longlong *)(lVar1 + 0x40)) {
    _Src = (void *)FUN_1801022b0(lVar1 + 0x20);
    uVar3 = FUN_1801022b0(lVar1 + 8);
    lVar4 = FUN_180103c90(lVar2,uVar3);
    if ((*(uint *)(lVar4 + 0x20) & 0x200) != 0) {
      operator_delete__(*(void **)(lVar4 + 0x28));
    }
    *(undefined4 *)(lVar4 + 0x20) = 0;
    *(undefined8 *)(lVar4 + 0x28) = 0;
    *(undefined8 *)(lVar4 + 0x30) = 0;
    lVar5 = -1;
    do {
      lVar6 = lVar5;
      lVar5 = lVar6 + 1;
    } while (*(char *)(lVar5 + (longlong)_Src) != '\0');
    _Dst = operator_new(lVar6 + 2);
    *(void **)(lVar4 + 0x28) = _Dst;
    memcpy(_Dst,_Src,lVar6 + 2);
    *(undefined4 *)(lVar4 + 0x20) = 0x200;
    *(longlong *)(lVar4 + 0x30) = *(longlong *)(lVar4 + 0x28) + lVar5;
  }
  return lVar2;
}

