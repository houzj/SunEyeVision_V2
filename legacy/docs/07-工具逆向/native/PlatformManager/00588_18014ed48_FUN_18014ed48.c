
undefined8 FUN_18014ed48(longlong param_1,longlong param_2,int param_3)

{
  int *piVar1;
  undefined4 uVar2;
  int iVar3;
  longlong lVar4;
  
  lVar4 = WSASocketW(2,1,0,param_2,0,1);
  if (lVar4 == -1) {
    uVar2 = WSAGetLastError();
    FUN_180148494(*(undefined8 *)(param_1 + 0x10),uVar2);
  }
  else {
    iVar3 = SetHandleInformation(lVar4,1);
    if (iVar3 == 0) {
      uVar2 = GetLastError();
      FUN_180148494(*(undefined8 *)(param_1 + 0x10),uVar2);
    }
    else {
      iVar3 = FUN_18014d618(*(undefined8 *)(param_1 + 0x10),param_1,lVar4,
                            *(undefined4 *)(param_2 + 0x4c),1);
      if (-1 < iVar3) {
        if (param_3 != 0) {
          *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x1000;
          *(undefined4 *)(param_1 + 200) = 0;
          *(undefined4 *)(param_1 + 0x70) = 0;
          *(undefined8 *)(param_1 + 0x88) = 0;
          *(undefined8 *)(param_1 + 0xb8) = 0;
          *(undefined8 *)(param_1 + 0xc0) = 0xffffffffffffffff;
          *(undefined8 *)(param_1 + 0xd0) = 0;
          *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x18000;
          *(undefined4 *)(param_1 + 0x70) = 0xd;
          *(longlong *)(param_1 + 0x68) = param_1;
        }
        *(uint *)(param_1 + 0x38) = *(uint *)(param_1 + 0x38) | 0x40000200;
        piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 0xb0);
        *piVar1 = *piVar1 + 1;
        return 0;
      }
    }
    closesocket(lVar4);
  }
  return 0xffffffff;
}

