
undefined8 FUN_1801d5b60(longlong param_1)

{
  ulonglong uVar1;
  ulonglong uVar2;
  
  if (**(longlong **)(param_1 + 0x20) == 0) {
    uVar2 = (*(longlong **)(param_1 + 0x20))[3];
    if (0 < (longlong)uVar2) {
      if ((longlong)uVar2 < 0) {
        uVar1 = 0;
        uVar2 = uVar1;
      }
      else {
        if (0x1fffffffffffffff < uVar2) {
                    /* WARNING: Subroutine does not return */
          std::_Xbad_alloc();
        }
        do {
          uVar1 = FUN_1801e90b0(uVar2 * 8,&DAT_1802b1a11);
          if (uVar1 != 0) break;
          uVar2 = (longlong)uVar2 / 2;
        } while (0 < (longlong)uVar2);
      }
      **(ulonglong **)(param_1 + 0x20) = uVar1;
      *(ulonglong *)(*(longlong *)(param_1 + 0x20) + 8) = uVar1;
      *(ulonglong *)(*(longlong *)(param_1 + 0x20) + 0x10) = uVar1;
      *(ulonglong *)(*(longlong *)(param_1 + 0x20) + 0x18) = uVar2;
    }
  }
  return *(undefined8 *)(*(longlong *)(param_1 + 0x20) + 0x18);
}

