
undefined8 FUN_180080ab0(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  char cVar2;
  BOOL BVar3;
  
  cVar2 = FUN_180080b50(param_1,*(undefined8 *)(param_2 + 8),1,param_4,0xfffffffffffffffe);
  if (cVar2 == '\0') {
    if (*(longlong **)(param_2 + 0x28) == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_function_call();
    }
    (**(code **)(**(longlong **)(param_2 + 0x28) + 0x10))();
    BVar3 = SetEvent(*(HANDLE *)(param_2 + 8));
    if (BVar3 == 0) {
      GetLastError();
    }
  }
  plVar1 = *(longlong **)(param_2 + 0x28);
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != (longlong *)(param_2 + 0x10));
    *(undefined8 *)(param_2 + 0x28) = 0;
  }
  plVar1 = *(longlong **)(param_2 + 0x28);
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != (longlong *)(param_2 + 0x10));
    *(undefined8 *)(param_2 + 0x28) = 0;
  }
  return 0;
}

