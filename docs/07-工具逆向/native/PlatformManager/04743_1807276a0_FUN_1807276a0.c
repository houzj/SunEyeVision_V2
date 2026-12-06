
undefined8 FUN_1807276a0(longlong param_1)

{
  code *pcVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  if (**(longlong **)(param_1 + 0x20) == 0) {
    uVar4 = (*(longlong **)(param_1 + 0x20))[3];
    if (0 < (longlong)uVar4) {
      if ((longlong)uVar4 < 0) {
        uVar3 = 0;
        uVar4 = uVar3;
      }
      else {
        if (0x1fffffffffffffff < uVar4) {
          __Xbad_alloc_std__YAXXZ();
          pcVar1 = (code *)swi(3);
          uVar2 = (*pcVar1)();
          return uVar2;
        }
        do {
          uVar3 = FUN_180746068(uVar4 * 8,0x180878bb9);
          if (uVar3 != 0) break;
          uVar4 = (longlong)uVar4 / 2;
        } while (0 < (longlong)uVar4);
      }
      **(ulonglong **)(param_1 + 0x20) = uVar3;
      *(ulonglong *)(*(longlong *)(param_1 + 0x20) + 8) = uVar3;
      *(ulonglong *)(*(longlong *)(param_1 + 0x20) + 0x10) = uVar3;
      *(ulonglong *)(*(longlong *)(param_1 + 0x20) + 0x18) = uVar4;
    }
  }
  return *(undefined8 *)(*(longlong *)(param_1 + 0x20) + 0x18);
}

