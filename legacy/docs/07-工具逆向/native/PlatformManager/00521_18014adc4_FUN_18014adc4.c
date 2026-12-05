
undefined8 FUN_18014adc4(longlong param_1,longlong param_2)

{
  int *piVar1;
  int iVar2;
  undefined8 uVar3;
  undefined4 uVar4;
  int iVar5;
  longlong lVar6;
  longlong lVar7;
  undefined8 uVar8;
  
  uVar8 = *(undefined8 *)(param_1 + 0x10);
  if (*(int *)(param_1 + 0xd8) == 0) {
    lVar7 = *(longlong *)(param_1 + 0x100);
    if (lVar7 != 0) {
      func_0x00018014a210(param_2);
      uVar3 = *(undefined8 *)(lVar7 + 0x50);
      *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x18000;
      *(undefined8 *)(param_2 + 0xe0) = uVar3;
      *(undefined8 *)(param_1 + 0x100) = *(undefined8 *)(lVar7 + 0x58);
      *(undefined8 *)(lVar7 + 0x58) = 0;
      *(undefined8 *)(lVar7 + 0x50) = 0xffffffffffffffff;
      if ((*(byte *)(param_1 + 0x38) & 1) == 0) {
        FUN_18014ac98(uVar8);
      }
      return 0;
    }
  }
  else {
    lVar7 = *(longlong *)(param_1 + 0x1a0);
    if (lVar7 != 0) {
      iVar2 = *(int *)(param_1 + 0x1a8);
      lVar6 = WSASocketW(2,1,0,lVar7,0,1);
      if (lVar6 == -1) {
        uVar4 = WSAGetLastError();
        FUN_180148494(*(undefined8 *)(param_2 + 0x10),uVar4);
      }
      else {
        iVar5 = SetHandleInformation(lVar6,1);
        if (iVar5 == 0) {
          uVar4 = GetLastError();
          FUN_180148494(*(undefined8 *)(param_2 + 0x10),uVar4);
        }
        else {
          iVar5 = FUN_18014d618(*(undefined8 *)(param_2 + 0x10),param_2,lVar6,
                                *(undefined4 *)(lVar7 + 0x4c),1);
          if (-1 < iVar5) {
            if (iVar2 != 0) {
              *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x1000;
              *(undefined4 *)(param_2 + 200) = 0;
              *(undefined4 *)(param_2 + 0x70) = 0;
              *(undefined8 *)(param_2 + 0x88) = 0;
              *(undefined8 *)(param_2 + 0xb8) = 0;
              *(undefined8 *)(param_2 + 0xc0) = 0xffffffffffffffff;
              *(undefined8 *)(param_2 + 0xd0) = 0;
              *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x18000;
              *(undefined4 *)(param_2 + 0x70) = 0xd;
              *(longlong *)(param_2 + 0x68) = param_2;
            }
            *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x40000200;
            piVar1 = (int *)(*(longlong *)(param_2 + 0x10) + 0xb0);
            *piVar1 = *piVar1 + 1;
            return 0;
          }
        }
        closesocket(lVar6);
      }
      return 0xffffffff;
    }
  }
  FUN_180148494(uVar8,0x2733);
  return 0xffffffff;
}

