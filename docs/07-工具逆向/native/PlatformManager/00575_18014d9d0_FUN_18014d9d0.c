
undefined8 FUN_18014d9d0(longlong param_1,undefined4 param_2,undefined8 param_3,undefined4 param_4)

{
  int iVar1;
  undefined4 uVar2;
  longlong lVar3;
  undefined8 uVar4;
  
  if (*(longlong *)(param_1 + 0xd8) == -1) {
    lVar3 = socket(param_2,1);
    if (lVar3 == -1) {
      iVar1 = WSAGetLastError();
code_r0x00018014da1c:
      FUN_180148494(*(undefined8 *)(param_1 + 0x10),iVar1);
    }
    else {
      iVar1 = SetHandleInformation(lVar3,1);
      if (iVar1 == 0) {
        uVar2 = GetLastError();
        FUN_180148494(*(undefined8 *)(param_1 + 0x10),uVar2);
      }
      else {
        iVar1 = FUN_18014d618(*(undefined8 *)(param_1 + 0x10),param_1,lVar3,param_2,0);
        if (-1 < iVar1) goto code_r0x00018014da7a;
      }
      closesocket(lVar3);
    }
    uVar4 = 0xffffffff;
  }
  else {
code_r0x00018014da7a:
    iVar1 = bind(*(undefined8 *)(param_1 + 0xd8),param_3,param_4);
    if (iVar1 == -1) {
      iVar1 = WSAGetLastError();
      if (iVar1 != 0x2740) goto code_r0x00018014da1c;
      *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x400;
      *(undefined4 *)(param_1 + 0xe0) = 0x2740;
    }
    *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x200;
    uVar4 = 0;
  }
  return uVar4;
}

