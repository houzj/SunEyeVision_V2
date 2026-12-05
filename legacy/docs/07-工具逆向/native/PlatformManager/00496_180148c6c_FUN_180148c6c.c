
void FUN_180148c6c(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  
  if (param_1 != 0x18085dc90) {
    plVar2 = (longlong *)(param_1 + 0x98);
    lVar1 = 3;
    do {
      if ((*plVar2 != 0) && (*plVar2 != -1)) {
        closesocket();
      }
      plVar2 = plVar2 + 1;
      lVar1 = lVar1 + -1;
    } while (lVar1 != 0);
    func_0x00018074608e(param_1);
  }
  return;
}

