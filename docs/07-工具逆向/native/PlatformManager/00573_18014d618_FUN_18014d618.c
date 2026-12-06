
undefined8
FUN_18014d618(longlong param_1,longlong param_2,undefined8 param_3,int param_4,int param_5)

{
  int iVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  undefined4 auStack_28 [4];
  
  auStack_28[0] = 1;
  iVar1 = ioctlsocket(param_3,0x8004667e,auStack_28);
  if (iVar1 == -1) {
    uVar2 = WSAGetLastError();
    goto code_r0x00018014d664;
  }
  lVar4 = CreateIoCompletionPort(param_3,*(undefined8 *)(param_1 + 0x40),param_3,0);
  if (lVar4 == 0) {
    if (param_5 != 0) {
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x100000;
      goto code_r0x00018014d699;
    }
  }
  else {
code_r0x00018014d699:
    if (param_4 == 0x17) {
      iVar1 = func_0x000180152de8();
    }
    else {
      iVar1 = func_0x000180152de0();
    }
    iVar3 = func_0x000180152dd0();
    if (((iVar3 == 0) || ((*(uint *)(param_2 + 0x38) & 0x100000) != 0)) || (iVar1 != 0)) {
code_r0x00018014d6eb:
      if (((*(uint *)(param_2 + 0x38) & 0x2000000) != 0) &&
         (iVar1 = FUN_18014d538(param_2,param_3,1), iVar1 != 0)) {
        return 0xffffffff;
      }
      if (((*(uint *)(param_2 + 0x38) & 0x4000000) != 0) &&
         (iVar1 = FUN_18014d58c(param_2,param_3,1), iVar1 != 0)) {
        return 0xffffffff;
      }
      *(undefined8 *)(param_2 + 0xd8) = param_3;
      if (param_4 == 0x17) {
        *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x1000000;
      }
      return 0;
    }
    iVar1 = func_0x000180152dc8(param_3,3);
    if (iVar1 != 0) {
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x40000;
      goto code_r0x00018014d6eb;
    }
    iVar1 = GetLastError();
    if (iVar1 == 1) goto code_r0x00018014d6eb;
  }
  uVar2 = GetLastError();
code_r0x00018014d664:
  FUN_180148494(param_1,uVar2);
  return 0xffffffff;
}

