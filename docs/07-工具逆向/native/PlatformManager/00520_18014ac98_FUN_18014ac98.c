
void FUN_18014ac98(longlong param_1,longlong param_2,longlong param_3,int param_4)

{
  ushort uVar1;
  int iVar2;
  uint uVar3;
  longlong lVar4;
  
  if (param_4 == 0) {
    lVar4 = CreateNamedPipeW(*(undefined8 *)(param_2 + 0xe8),0x40000003,0,0xff,0x10000,0x10000,0,0);
    *(longlong *)(param_3 + 0x50) = lVar4;
    if (lVar4 != -1) {
      iVar2 = FUN_18014a32c(param_1,param_2,lVar4,0);
      if (iVar2 == 0) goto code_r0x00018014ad0a;
code_r0x00018014ad4c:
      CloseHandle(*(undefined8 *)(param_3 + 0x50));
      *(undefined8 *)(param_3 + 0x50) = 0xffffffffffffffff;
    }
    iVar2 = GetLastError();
    if (iVar2 < 1) {
      uVar3 = GetLastError();
    }
    else {
      uVar1 = GetLastError();
      uVar3 = uVar1 | 0x80070000;
    }
    *(longlong *)(param_3 + 0x20) = (longlong)(int)uVar3;
  }
  else {
code_r0x00018014ad0a:
    func_0x000180746610(param_3 + 0x20,0,0x20);
    iVar2 = ConnectNamedPipe(*(undefined8 *)(param_3 + 0x50),param_3 + 0x20);
    if (iVar2 != 0) goto code_r0x00018014ada9;
    iVar2 = GetLastError();
    if (iVar2 == 0x3e5) goto code_r0x00018014ada9;
    iVar2 = GetLastError();
    if (iVar2 != 0x217) goto code_r0x00018014ad4c;
    *(undefined8 *)(param_3 + 0x20) = 0;
  }
  *(undefined8 *)(param_3 + 0x48) = 0;
  if (*(longlong *)(param_1 + 0x50) == 0) {
    *(longlong *)(param_3 + 0x48) = param_3;
  }
  else {
    *(undefined8 *)(param_3 + 0x48) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = param_3;
  }
  *(longlong *)(param_1 + 0x50) = param_3;
code_r0x00018014ada9:
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
  return;
}

