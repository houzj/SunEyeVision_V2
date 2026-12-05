
ulonglong FUN_180084f34(undefined8 param_1)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  undefined8 uVar4;
  code *pcVar5;
  ulonglong uVar6;
  
  uVar4 = GetModuleHandleA(&UNK_180778698);
  pcVar5 = (code *)GetProcAddress(uVar4,&UNK_180778680);
  if (pcVar5 == (code *)0x0) {
    uVar6 = FUN_180084ed0(param_1);
  }
  else {
    iVar1 = (*pcVar5)(0x52534d42,0,0,0);
    if (iVar1 == 0) {
      uVar6 = GetLastError();
    }
    else {
      uVar4 = func_0x000180746094(iVar1);
      iVar2 = (*pcVar5)(0x52534d42,0,uVar4,iVar1);
      if (iVar2 == iVar1) {
        uVar3 = func_0x000180084b2c(uVar4,iVar1,param_1);
      }
      else {
        uVar3 = GetLastError();
      }
      uVar6 = (ulonglong)uVar3;
      func_0x00018074608e(uVar4);
    }
  }
  return uVar6;
}

