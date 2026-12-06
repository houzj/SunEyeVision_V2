
void thunk_FUN_18015b520(longlong param_1)

{
  longlong lVar1;
  int *piVar2;
  undefined4 uVar3;
  char cVar4;
  int iVar5;
  int *piVar6;
  undefined8 uVar7;
  int aiStackX_8 [2];
  longlong lStackX_10;
  
  lVar1 = param_1 + 0x130;
  lStackX_10 = lVar1;
  iVar5 = _Mtx_lock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  aiStackX_8[0] = 0;
  piVar2 = (int *)(param_1 + 300);
  *piVar2 = *piVar2 + -1;
  piVar6 = aiStackX_8;
  if (-1 < *piVar2) {
    piVar6 = piVar2;
  }
  *piVar2 = *piVar6;
  iVar5 = _Mtx_lock(param_1 + 0x10);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  uVar3 = *(undefined4 *)(param_1 + 0x54);
  iVar5 = _Mtx_unlock(param_1 + 0x10);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  cVar4 = FUN_18001dbc0(1);
  if (cVar4 != '\0') {
    uVar7 = FUN_18001db50();
    FUN_180015b40(uVar7,1,
                  "[%s@%d] Current procedure num is %d, group num is %d, thread pool worker num is %d"
                  ,"CVmThreadPool::NotifyDelGroupEvent",0x96,*(undefined4 *)(param_1 + 0x128),
                  *piVar2,uVar3);
  }
  iVar5 = _Mtx_unlock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  return;
}

