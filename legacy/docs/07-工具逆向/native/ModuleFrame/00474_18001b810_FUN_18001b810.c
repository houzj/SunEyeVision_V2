
void FUN_18001b810(longlong param_1,ulonglong param_2)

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
  if ((uVar1 != 0) && (_Dst = operator_new(uVar1), _Dst == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  memmove(_Dst,_Src,*(size_t *)(param_1 + 0x10));
  *(void **)(param_1 + 8) = _Dst;
  *(ulonglong *)(param_1 + 0x18) = uVar1;
  if (_Src != (void *)(param_1 + 0x20)) {
    operator_delete(_Src);
  }
  return;
}

