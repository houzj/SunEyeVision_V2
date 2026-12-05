
undefined4 FUN_1800132e0(undefined8 param_1,longlong param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  undefined8 *puVar7;
  
  uVar5 = 0;
  iVar3 = *(int *)(param_2 + 0x170);
  uVar6 = 0;
  if ((iVar3 != 0) && (uVar6 = uVar5, iVar3 != 1)) {
    if (iVar3 == 2) {
      uVar6 = *(undefined4 *)(param_2 + 0x174);
    }
    else if (iVar3 == 3) {
      if (*(longlong *)(param_2 + 0x198) == 0) {
        cVar2 = FUN_18001dbc0(4);
        if (cVar2 != '\0') {
          uVar4 = FUN_18001db50();
          FUN_180015b40(uVar4,4,"[%s@%d] The module index IntRstPtr is null",
                        "CAbstractIOObject::GetIndexFromVariable",0x17b);
        }
        return 0;
      }
      lVar1 = *(longlong *)(*(longlong *)(param_2 + 0x198) + 0x10);
      if (lVar1 != 0) {
        if (0 < *(int *)(lVar1 + 0x68)) {
          return *(undefined4 *)(*(longlong *)(lVar1 + 0x70) + 8);
        }
        iVar3 = -0x1fffffec;
        if (*(int *)(lVar1 + 0x68) == 0) {
          iVar3 = -0x1ffffcec;
        }
        if (iVar3 == 0) {
          return 0;
        }
      }
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        puVar7 = (undefined8 *)(param_2 + 0x178);
        if (0xf < *(ulonglong *)(param_2 + 400)) {
          puVar7 = (undefined8 *)*puVar7;
        }
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Get index value faild, name[%s]. use 0 instead",
                      "CAbstractIOObject::GetIndexFromVariable",0x183,puVar7);
        return 0;
      }
    }
    else {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Invalid index param, please have a check",
                      "CAbstractIOObject::GetIndexFromVariable",0x18b);
        return 0;
      }
    }
  }
  return uVar6;
}

