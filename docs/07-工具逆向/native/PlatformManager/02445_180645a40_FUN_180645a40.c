
void FUN_180645a40(longlong *param_1)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  
  lVar1 = *param_1;
  if (lVar1 != 0) {
    for (lVar3 = lVar1; lVar3 != param_1[1]; lVar3 = lVar3 + 0x10) {
      if (*(int *)(lVar3 + 8) != 0) {
        _terminate__YAXXZ();
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
    }
    __3_YAXPEAX_Z(lVar1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

