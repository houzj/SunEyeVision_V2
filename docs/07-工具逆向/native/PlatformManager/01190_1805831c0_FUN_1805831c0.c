
void FUN_1805831c0(longlong param_1,ulonglong param_2)

{
  longlong lVar1;
  code *pcVar2;
  longlong lVar3;
  ulonglong uVar4;
  
  lVar1 = *(longlong *)(param_1 + 8);
  uVar4 = (*(ulonglong *)(param_1 + 0x18) >> 1) + *(longlong *)(param_1 + 0x18);
  if (uVar4 < param_2) {
    uVar4 = param_2;
  }
  lVar3 = 0;
  if ((uVar4 != 0) && (lVar3 = __2_YAPEAX_K_Z(uVar4), lVar3 == 0)) {
    __Xbad_alloc_std__YAXXZ();
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  memmove(lVar3,lVar1,*(undefined8 *)(param_1 + 0x10));
  *(longlong *)(param_1 + 8) = lVar3;
  *(ulonglong *)(param_1 + 0x18) = uVar4;
  if (lVar1 != param_1 + 0x20) {
    __3_YAXPEAX_Z(lVar1);
  }
  return;
}

