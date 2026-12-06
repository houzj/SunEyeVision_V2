
void FUN_180149490(longlong param_1,ulonglong param_2)

{
  void *_Src;
  void *_Dst;
  ulonglong uVar1;
  
  _Src = *(void **)(param_1 + 8);
  uVar1 = (*(ulonglong *)(param_1 + 0x18) >> 1) + *(longlong *)(param_1 + 0x18);
  if (uVar1 < param_2) {
    uVar1 = param_2;
  }
  _Dst = (void *)0x0;
  if (uVar1 != 0) {
    if (uVar1 < 0x8000000000000000) {
      _Dst = operator_new(uVar1 * 2);
      if (_Dst != (void *)0x0) goto LAB_1801494ec;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1801494ec:
  memmove(_Dst,_Src,(*(longlong *)(param_1 + 0x10) * 2 >> 1) * 2);
  *(void **)(param_1 + 8) = _Dst;
  *(ulonglong *)(param_1 + 0x18) = uVar1;
  if (_Src != (void *)(param_1 + 0x20)) {
    operator_delete(_Src);
  }
  return;
}

