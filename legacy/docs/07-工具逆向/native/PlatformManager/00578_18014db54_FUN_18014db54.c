
void FUN_18014db54(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  longlong lVar2;
  undefined2 uVar3;
  ushort uVar4;
  int iVar5;
  uint uVar6;
  longlong lVar7;
  undefined1 auStackX_8 [8];
  
  lVar2 = *(longlong *)(param_1 + 0x10);
  uVar3 = 0x17;
  if ((*(uint *)(param_1 + 0x38) & 0x1000000) == 0) {
    uVar3 = 2;
  }
  lVar7 = socket(uVar3,1);
  if (lVar7 == -1) {
    iVar5 = WSAGetLastError();
    if (iVar5 < 1) {
      uVar6 = WSAGetLastError();
    }
    else {
      uVar4 = WSAGetLastError();
      uVar6 = uVar4 | 0x80070000;
    }
    *(longlong *)(param_2 + 0x20) = (longlong)(int)uVar6;
  }
  else {
    iVar5 = SetHandleInformation(lVar7,1);
    if (iVar5 == 0) {
      iVar5 = GetLastError();
      if (iVar5 < 1) {
        uVar6 = GetLastError();
      }
      else {
        uVar4 = GetLastError();
        uVar6 = uVar4 | 0x80070000;
      }
      *(undefined8 *)(param_2 + 0x48) = 0;
      *(longlong *)(param_2 + 0x20) = (longlong)(int)uVar6;
      if (*(longlong *)(lVar2 + 0x50) == 0) {
        *(longlong *)(param_2 + 0x48) = param_2;
      }
      else {
        *(undefined8 *)(param_2 + 0x48) = *(undefined8 *)(*(longlong *)(lVar2 + 0x50) + 0x48);
        *(longlong *)(*(longlong *)(lVar2 + 0x50) + 0x48) = param_2;
      }
      *(longlong *)(lVar2 + 0x50) = param_2;
      *(int *)(param_1 + 0x60) = *(int *)(param_1 + 0x60) + 1;
      closesocket(lVar7);
      return;
    }
    plVar1 = (longlong *)(param_2 + 0x20);
    func_0x000180746610(plVar1,0,0x20);
    if ((*(uint *)(param_1 + 0x38) & 0x100000) != 0) {
      *(ulonglong *)(param_2 + 0x38) = *(ulonglong *)(param_2 + 0x178) | 1;
    }
    iVar5 = (**(code **)(param_1 + 0x100))
                      (*(undefined8 *)(param_1 + 0xd8),lVar7,param_2 + 0x58,0,0x80,0x80,auStackX_8,
                       plVar1);
    if (iVar5 == 0) {
      iVar5 = GetLastError();
      if (iVar5 != 0x3e5) {
        iVar5 = WSAGetLastError();
        if (iVar5 < 1) {
          uVar6 = WSAGetLastError();
        }
        else {
          uVar4 = WSAGetLastError();
          uVar6 = uVar4 | 0x80070000;
        }
        *(undefined8 *)(param_2 + 0x48) = 0;
        *plVar1 = (longlong)(int)uVar6;
        if (*(longlong *)(lVar2 + 0x50) == 0) {
          *(longlong *)(param_2 + 0x48) = param_2;
        }
        else {
          *(undefined8 *)(param_2 + 0x48) = *(undefined8 *)(*(longlong *)(lVar2 + 0x50) + 0x48);
          *(longlong *)(*(longlong *)(lVar2 + 0x50) + 0x48) = param_2;
        }
        *(longlong *)(lVar2 + 0x50) = param_2;
        *(int *)(param_1 + 0x60) = *(int *)(param_1 + 0x60) + 1;
        closesocket(lVar7);
        if ((*(uint *)(param_1 + 0x38) & 0x100000) == 0) {
          return;
        }
        CloseHandle(*(undefined8 *)(param_2 + 0x38));
        *(undefined8 *)(param_2 + 0x178) = 0;
        return;
      }
    }
    else if ((*(uint *)(param_1 + 0x38) & 0x40000) != 0) {
      *(longlong *)(param_2 + 0x50) = lVar7;
      *(int *)(param_1 + 0x60) = *(int *)(param_1 + 0x60) + 1;
      *(undefined8 *)(param_2 + 0x48) = 0;
      if (*(longlong *)(lVar2 + 0x50) == 0) {
        *(longlong *)(param_2 + 0x48) = param_2;
      }
      else {
        *(undefined8 *)(param_2 + 0x48) = *(undefined8 *)(*(longlong *)(lVar2 + 0x50) + 0x48);
        *(longlong *)(*(longlong *)(lVar2 + 0x50) + 0x48) = param_2;
      }
      *(longlong *)(lVar2 + 0x50) = param_2;
      return;
    }
    *(longlong *)(param_2 + 0x50) = lVar7;
    *(int *)(param_1 + 0x60) = *(int *)(param_1 + 0x60) + 1;
    if ((*(uint *)(param_1 + 0x38) & 0x100000) == 0) {
      return;
    }
    if (*(longlong *)(param_2 + 0x180) != -1) {
      return;
    }
    iVar5 = RegisterWaitForSingleObject
                      ((longlong *)(param_2 + 0x180),*(undefined8 *)(param_2 + 0x178),FUN_18014db18,
                       param_2,0xffffffff,4);
    if (iVar5 != 0) {
      return;
    }
    iVar5 = GetLastError();
    if (iVar5 < 1) {
      uVar6 = GetLastError();
    }
    else {
      uVar4 = GetLastError();
      uVar6 = uVar4 | 0x80070000;
    }
    *plVar1 = (longlong)(int)uVar6;
  }
  *(undefined8 *)(param_2 + 0x48) = 0;
  if (*(longlong *)(lVar2 + 0x50) == 0) {
    *(longlong *)(param_2 + 0x48) = param_2;
  }
  else {
    *(undefined8 *)(param_2 + 0x48) = *(undefined8 *)(*(longlong *)(lVar2 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(lVar2 + 0x50) + 0x48) = param_2;
  }
  *(longlong *)(lVar2 + 0x50) = param_2;
  *(int *)(param_1 + 0x60) = *(int *)(param_1 + 0x60) + 1;
  return;
}

