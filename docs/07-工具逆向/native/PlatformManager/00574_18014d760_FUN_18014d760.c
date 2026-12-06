
void FUN_18014d760(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  uint uVar2;
  code *pcVar3;
  longlong lVar4;
  int iVar5;
  undefined4 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined4 uVar9;
  
  uVar2 = *(uint *)(param_2 + 7);
  if ((((uVar2 >> 0xc & 1) != 0) && (param_2[0x1a] != 0)) && (*(int *)(param_2 + 0x19) == 0)) {
    uVar9 = 0xffffffff;
    piVar1 = (int *)((longlong)param_2 + 100);
    *piVar1 = *piVar1 + -1;
    if (((*piVar1 == 0) && ((uVar2 & 1) == 0)) &&
       (((uVar2 & 0x40) != 0 && (*(uint *)(param_2 + 7) = uVar2 & 0xffffffbf, (uVar2 & 0x20) != 0)))
       ) {
      *(int *)(param_2[2] + 0x10) = *(int *)(param_2[2] + 0x10) + -1;
    }
    **(undefined8 **)(param_2[0x1a] + 0x18) = *(undefined8 *)(param_2[0x1a] + 0x10);
    *(undefined8 *)(*(longlong *)(param_2[0x1a] + 0x10) + 8) = *(undefined8 *)(param_2[0x1a] + 0x18)
    ;
    if ((*(byte *)(param_2 + 7) & 1) == 0) {
      iVar5 = shutdown(param_2[0x1b],1);
      if (iVar5 == -1) {
        uVar6 = WSAGetLastError();
        FUN_180148494(param_1,uVar6);
      }
      else {
        uVar9 = 0;
      }
    }
    else {
      FUN_180148670(param_1,0x3b);
    }
    pcVar3 = *(code **)(param_2[0x1a] + 0x58);
    if (pcVar3 != (code *)0x0) {
      (*pcVar3)(param_2[0x1a],uVar9);
    }
    uVar2 = *(uint *)(param_2 + 7);
    param_2[0x1a] = 0;
    *(int *)(param_2 + 0xc) = *(int *)(param_2 + 0xc) + -1;
    if ((uVar2 & 1) == 0) {
      return;
    }
    if (*(int *)(param_2 + 0xc) != 0) {
      return;
    }
    if ((uVar2 & 4) != 0) {
      return;
    }
    *(uint *)(param_2 + 7) = uVar2 | 4;
    param_2[6] = *(undefined8 *)(param_1 + 0x58);
    *(undefined8 **)(param_1 + 0x58) = param_2;
    return;
  }
  if ((uVar2 & 1) == 0) {
    return;
  }
  if (*(int *)(param_2 + 0xc) != 0) {
    return;
  }
  if ((uVar2 & 0x20000000) == 0) {
    closesocket(param_2[0x1b]);
    *(uint *)(param_2 + 7) = *(uint *)(param_2 + 7) | 0x20000000;
  }
  if ((*(uint *)(param_2 + 7) & 0x1000) == 0) {
    if (param_2[0x1d] != 0) {
      if ((*(uint *)(param_2 + 7) & 0x100000) != 0) {
        lVar8 = 0;
        lVar7 = 0x20;
        do {
          lVar4 = param_2[0x1d];
          if (*(longlong *)(lVar8 + 0x180 + lVar4) != -1) {
            UnregisterWait();
            *(undefined8 *)(lVar8 + 0x180 + lVar4) = 0xffffffffffffffff;
          }
          if (*(longlong *)(lVar8 + 0x178 + lVar4) != 0) {
            CloseHandle();
            *(undefined8 *)(lVar8 + 0x178 + lVar4) = 0;
          }
          lVar8 = lVar8 + 400;
          lVar7 = lVar7 + -1;
        } while (lVar7 != 0);
      }
      func_0x00018074608e(param_2[0x1d]);
      param_2[0x1d] = 0;
    }
    if ((*(uint *)(param_2 + 7) & 0x1000) == 0) goto code_r0x00018014d97b;
  }
  if ((*(uint *)(param_2 + 7) & 0x100000) != 0) {
    if (param_2[0x18] != -1) {
      UnregisterWait();
      param_2[0x18] = 0xffffffffffffffff;
    }
    if (param_2[0x17] != 0) {
      CloseHandle();
      param_2[0x17] = 0;
    }
  }
code_r0x00018014d97b:
  *(undefined8 *)param_2[5] = param_2[4];
  *(undefined8 *)(param_2[4] + 8) = param_2[5];
  *(int *)(param_2[2] + 0x10) = *(int *)(param_2[2] + 0x10) + -1;
  *(uint *)(param_2 + 7) = *(uint *)(param_2 + 7) | 2;
  if ((code *)*param_2 != (code *)0x0) {
    (*(code *)*param_2)(param_2);
  }
  *(int *)(param_1 + 0xb0) = *(int *)(param_1 + 0xb0) + -1;
  return;
}

