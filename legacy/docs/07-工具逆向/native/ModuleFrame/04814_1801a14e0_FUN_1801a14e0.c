
undefined1 FUN_1801a14e0(undefined8 *param_1,longlong *param_2)

{
  byte bVar1;
  longlong lVar2;
  byte *pbVar3;
  ulonglong uVar4;
  char cVar5;
  uint uVar6;
  longlong *plVar7;
  longlong lVar8;
  longlong lVar9;
  ulonglong uVar10;
  undefined1 local_28 [16];
  
  plVar7 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_28);
  lVar2 = *plVar7;
  plVar7 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  do {
    pbVar3 = (byte *)*param_1;
    uVar10 = 0;
    if (pbVar3 < (byte *)param_1[1]) {
      bVar1 = *pbVar3;
      uVar10 = (ulonglong)bVar1;
      if (0x7f < bVar1) goto LAB_1801a1551;
      *(uint *)(param_1 + 4) = (uint)bVar1;
      *param_1 = pbVar3 + 1;
    }
    else {
LAB_1801a1551:
      uVar6 = FUN_1801a6440(param_1,uVar10);
      uVar10 = (ulonglong)uVar6;
      *(uint *)(param_1 + 4) = uVar6;
    }
    if (((int)uVar10 == 0) || (((byte)uVar10 & 7) == 4)) {
      return 1;
    }
    lVar8 = 0;
    if (lVar2 == 0) {
LAB_1801a15ea:
      cVar5 = FUN_1801a01c0(uVar10,lVar8,param_2,param_1);
    }
    else {
      uVar4 = uVar10 >> 3;
      lVar8 = FUN_180183840(lVar2,uVar4);
      if (lVar8 != 0) goto LAB_1801a15ea;
      lVar9 = FUN_180183710(lVar2,uVar4);
      if (lVar9 != 0) {
        if (param_1[8] == 0) {
          lVar8 = (**(code **)(*plVar7 + 0x268))(plVar7,uVar4);
        }
        else {
          lVar8 = FUN_1801835b0(param_1[8],lVar2,uVar4);
        }
        if (lVar8 != 0) goto LAB_1801a15ea;
      }
      if ((*(char *)(*(longlong *)(lVar2 + 0x20) + 0x48) == '\0') || ((int)uVar10 != 0xb))
      goto LAB_1801a15ea;
      cVar5 = FUN_1801a1160(param_1,param_2);
    }
    if (cVar5 == '\0') {
      return 0;
    }
  } while( true );
}

