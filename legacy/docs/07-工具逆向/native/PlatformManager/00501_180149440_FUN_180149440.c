
void FUN_180149440(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  longlong lVar2;
  ushort uVar3;
  int iVar4;
  uint uVar5;
  
  plVar1 = (longlong *)(param_2 + 0x68);
  func_0x000180746610(plVar1,0,0x20);
  iVar4 = ReadDirectoryChangesW
                    (*(undefined8 *)(param_2 + 0x98),*(undefined8 *)(param_2 + 200),0x1000,0,0x17f,0
                     ,plVar1,0);
  if (iVar4 == 0) {
    iVar4 = GetLastError();
    if (iVar4 < 1) {
      uVar5 = GetLastError();
    }
    else {
      uVar3 = GetLastError();
      uVar5 = uVar3 | 0x80070000;
    }
    lVar2 = param_2 + 0x48;
    *plVar1 = (longlong)(int)uVar5;
    *(undefined8 *)(param_2 + 0x90) = 0;
    if (*(longlong *)(param_1 + 0x50) == 0) {
      *(longlong *)(param_2 + 0x90) = lVar2;
    }
    else {
      *(undefined8 *)(param_2 + 0x90) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
      *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar2;
    }
    *(longlong *)(param_1 + 0x50) = lVar2;
  }
  *(undefined4 *)(param_2 + 0xa0) = 1;
  return;
}

