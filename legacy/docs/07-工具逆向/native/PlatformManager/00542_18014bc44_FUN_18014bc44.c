
void FUN_18014bc44(longlong param_1,longlong param_2)

{
  longlong lVar1;
  longlong *plVar2;
  ushort uVar3;
  int iVar4;
  uint uVar5;
  undefined4 uVar6;
  longlong lVar7;
  longlong *plVar8;
  undefined4 uVar9;
  
  lVar1 = param_2 + 0x68;
  if ((*(uint *)(param_2 + 0x38) & 0x1000000) == 0) {
    plVar2 = (longlong *)(param_2 + 0x88);
    func_0x000180746610(plVar2,0,0x20);
    if ((*(uint *)(param_2 + 0x38) & 0x100000) != 0) {
      *(ulonglong *)(param_2 + 0xa0) = *(ulonglong *)(param_2 + 0xb8) | 1;
    }
    plVar8 = plVar2;
    iVar4 = ReadFile(*(undefined8 *)(param_2 + 0xe0),0x18085dd70,0,0,plVar2);
    uVar9 = (undefined4)((ulonglong)plVar8 >> 0x20);
    if (iVar4 != 0) {
code_r0x00018014bd0b:
      if ((*(uint *)(param_2 + 0x38) & 0x100000) != 0) {
        if (*(longlong *)(param_2 + 0xb8) == 0) {
          lVar7 = CreateEventA(0,0,0,0);
          *(longlong *)(param_2 + 0xb8) = lVar7;
          if (lVar7 == 0) {
            uVar6 = GetLastError();
            FUN_180149034(uVar6,&UNK_1807c48f0);
          }
        }
        if (*(longlong *)(param_2 + 0xc0) == -1) {
          iVar4 = RegisterWaitForSingleObject
                            ((longlong *)(param_2 + 0xc0),*(undefined8 *)(param_2 + 0xa0),
                             FUN_18014db18,lVar1,CONCAT44(uVar9,0xffffffff),4);
          if (iVar4 == 0) goto code_r0x00018014bd7b;
        }
      }
      goto code_r0x00018014bdcb;
    }
    iVar4 = GetLastError();
    if (iVar4 == 0x3e5) goto code_r0x00018014bd0b;
code_r0x00018014bd7b:
    iVar4 = GetLastError();
    if (iVar4 < 1) {
      uVar5 = GetLastError();
    }
    else {
      uVar3 = GetLastError();
      uVar5 = uVar3 | 0x80070000;
    }
    *plVar2 = (longlong)(int)uVar5;
  }
  else {
    iVar4 = QueueUserWorkItem(FUN_18014af3c,lVar1,0x10);
    if (iVar4 != 0) {
code_r0x00018014bdcb:
      FUN_18014bc1c(param_2);
      goto code_r0x00018014bdd3;
    }
    iVar4 = GetLastError();
    if (iVar4 < 1) {
      uVar5 = GetLastError();
    }
    else {
      uVar3 = GetLastError();
      uVar5 = uVar3 | 0x80070000;
    }
    *(longlong *)(param_2 + 0x88) = (longlong)(int)uVar5;
  }
  *(undefined8 *)(param_2 + 0xb0) = 0;
  if (*(longlong *)(param_1 + 0x50) == 0) {
    *(longlong *)(param_2 + 0xb0) = lVar1;
  }
  else {
    *(undefined8 *)(param_2 + 0xb0) = *(undefined8 *)(*(longlong *)(param_1 + 0x50) + 0x48);
    *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x48) = lVar1;
  }
  *(longlong *)(param_1 + 0x50) = lVar1;
code_r0x00018014bdd3:
  *(uint *)(param_2 + 0x38) = *(uint *)(param_2 + 0x38) | 0x20000;
  *(int *)(param_2 + 0x60) = *(int *)(param_2 + 0x60) + 1;
  return;
}

