
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1801a1720(longlong param_1,longlong *param_2,longlong param_3)

{
  int iVar1;
  byte *pbVar2;
  char cVar3;
  undefined1 uVar4;
  int iVar5;
  undefined4 uVar6;
  longlong *plVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  byte *pbVar12;
  undefined8 *puVar13;
  uint uVar14;
  undefined1 auStack_a8 [32];
  undefined1 *local_88;
  int local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_68 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  plVar7 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  if ((((*(char *)(param_1 + 0x44) == '\0') ||
       (*(char *)(*(longlong *)(*(longlong *)(param_1 + 0x50) + 0x20) + 0x48) == '\0')) ||
      (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_1 + 0x3c) * 4) != 10)) ||
     (*(int *)(param_1 + 0x40) == 3)) {
    if (*(int *)(param_1 + 0x40) == 3) {
      iVar5 = (**(code **)(*plVar7 + 0x28))();
    }
    else {
      cVar3 = (**(code **)(*plVar7 + 0x20))(plVar7,param_2,param_1);
      iVar5 = 0;
      if (cVar3 != '\0') {
        iVar5 = 1;
      }
    }
    local_78 = iVar5;
    cVar3 = FUN_180191e80(param_1);
    if ((cVar3 != '\0') && (0 < iVar5)) {
      uVar14 = *(int *)(param_1 + 0x38) * 8 | 2;
      uVar8 = (ulonglong)uVar14;
      if (*(int *)(param_3 + 0x10) < 5) {
        FUN_1801a72e0(param_3);
      }
      else {
        pbVar2 = *(byte **)(param_3 + 8);
        pbVar12 = pbVar2;
        while (0x7f < uVar14) {
          *pbVar12 = (byte)uVar8 | 0x80;
          uVar8 = uVar8 >> 7;
          pbVar12 = pbVar12 + 1;
          uVar14 = (uint)uVar8;
        }
        *pbVar12 = (byte)uVar8;
        iVar5 = ((int)pbVar12 + 1) - (int)pbVar2;
        *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar5;
        *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar5;
      }
      uVar8 = FUN_18019fb30(param_1,param_2);
      uVar14 = (uint)uVar8;
      if (*(int *)(param_3 + 0x10) < 5) {
        FUN_1801a72e0(param_3,uVar8 & 0xffffffff);
      }
      else {
        pbVar2 = *(byte **)(param_3 + 8);
        pbVar12 = pbVar2;
        while (0x7f < uVar14) {
          *pbVar12 = (byte)uVar8 | 0x80;
          uVar8 = uVar8 >> 7 & 0x1ffffff;
          pbVar12 = pbVar12 + 1;
          uVar14 = (uint)uVar8;
        }
        *pbVar12 = (byte)uVar8;
        iVar5 = ((int)pbVar12 + 1) - (int)pbVar2;
        *(longlong *)(param_3 + 8) = *(longlong *)(param_3 + 8) + (longlong)iVar5;
        *(int *)(param_3 + 0x10) = *(int *)(param_3 + 0x10) - iVar5;
      }
    }
    iVar5 = 0;
    if (0 < local_78) {
      do {
        switch(*(undefined4 *)(param_1 + 0x3c)) {
        case 1:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x170))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xa8))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019e870(*(undefined4 *)(param_1 + 0x38),(int)uVar10,param_3);
          }
          else {
            local_70 = uVar10;
            FUN_1801a7140(param_3,uVar10);
          }
          break;
        case 2:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x168))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0xa0))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019ea50(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            local_70 = CONCAT44(local_70._4_4_,uVar6);
            FUN_1801a70f0(param_3,uVar6);
          }
          break;
        case 3:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x150))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x88))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019f500(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1801a7350(param_3);
          }
          break;
        case 4:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x160))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x98))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019f500(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1801a7350(param_3);
          }
          break;
        case 5:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x148))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x80))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019e8f0(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            FUN_18019ebc0(uVar6,param_3);
          }
          break;
        case 6:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x160))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x98))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019ee40(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1801a7140(param_3);
          }
          break;
        case 7:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x158))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x90))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019e9d0(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            FUN_1801a70f0(param_3);
          }
          break;
        case 8:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar4 = (**(code **)(*plVar7 + 0x178))();
          }
          else {
            uVar4 = (**(code **)(*plVar7 + 0xb0))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019e460(*(undefined4 *)(param_1 + 0x38),uVar4,param_3);
          }
          else {
            FUN_18019e530(uVar4,param_3);
          }
          break;
        case 9:
          iVar1 = *(int *)(*(longlong *)(param_1 + 0x30) + 0x7c);
          local_48 = 0xf;
          local_50 = 0;
          local_60 = 0;
          if (*(int *)(param_1 + 0x40) == 3) {
            local_88 = &local_60;
            puVar11 = (undefined8 *)(**(code **)(*plVar7 + 0x1a0))(plVar7);
          }
          else {
            puVar11 = (undefined8 *)(**(code **)(*plVar7 + 0xd8))(plVar7,param_2,param_1);
          }
          if (iVar1 == 3) {
            puVar13 = puVar11;
            if (0xf < (ulonglong)puVar11[3]) {
              puVar13 = (undefined8 *)*puVar11;
            }
            FUN_18019e290(puVar13,*(undefined4 *)(puVar11 + 2),1);
          }
          FUN_18019f090(*(undefined4 *)(param_1 + 0x38),puVar11,param_3);
          if (0xf < local_48) {
            operator_delete((void *)CONCAT71(uStack_5f,local_60));
          }
          break;
        case 10:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x198))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xd0))(plVar7,param_2,param_1);
          }
          FUN_18019ead0(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          break;
        case 0xb:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x198))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xd0))(plVar7,param_2,param_1,0);
          }
          FUN_18019ec30(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          break;
        case 0xc:
          local_48 = 0xf;
          local_50 = 0;
          local_60 = 0;
          if (*(int *)(param_1 + 0x40) == 3) {
            local_88 = &local_60;
            uVar10 = (**(code **)(*plVar7 + 0x1a0))(plVar7,param_2,param_1,iVar5);
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0xd8))(plVar7,param_2,param_1,&local_60);
          }
          FUN_18019e590(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          if (0xf < local_48) {
            operator_delete((void *)CONCAT71(uStack_5f,local_60));
          }
          break;
        case 0xd:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x158))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x90))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019f3d0(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            FUN_18019f4a0(uVar6,param_3);
          }
          break;
        case 0xe:
          if (*(int *)(param_1 + 0x40) == 3) {
            lVar9 = (**(code **)(*plVar7 + 0x188))();
          }
          else {
            lVar9 = (**(code **)(*plVar7 + 0xc0))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019e8f0(*(undefined4 *)(param_1 + 0x38),*(undefined4 *)(lVar9 + 0x10),param_3);
          }
          else {
            FUN_18019ebc0(*(undefined4 *)(lVar9 + 0x10),param_3);
          }
          break;
        case 0xf:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x148))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x80))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019e9d0(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            FUN_1801a70f0(param_3);
          }
          break;
        case 0x10:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar10 = (**(code **)(*plVar7 + 0x150))();
          }
          else {
            uVar10 = (**(code **)(*plVar7 + 0x88))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019ee40(*(undefined4 *)(param_1 + 0x38),uVar10,param_3);
          }
          else {
            FUN_1801a7140(param_3);
          }
          break;
        case 0x11:
          if (*(int *)(param_1 + 0x40) == 3) {
            uVar6 = (**(code **)(*plVar7 + 0x148))();
          }
          else {
            uVar6 = (**(code **)(*plVar7 + 0x80))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019eec0(*(undefined4 *)(param_1 + 0x38),uVar6,param_3);
          }
          else {
            FUN_18019ef90(uVar6,param_3);
          }
          break;
        case 0x12:
          if (*(int *)(param_1 + 0x40) == 3) {
            lVar9 = (**(code **)(*plVar7 + 0x150))();
          }
          else {
            lVar9 = (**(code **)(*plVar7 + 0x88))(plVar7,param_2,param_1);
          }
          if (cVar3 == '\0') {
            FUN_18019f000(*(undefined4 *)(param_1 + 0x38),lVar9,param_3);
          }
          else {
            FUN_1801a7350(param_3,lVar9 >> 0x3f ^ lVar9 * 2);
          }
        }
        iVar5 = iVar5 + 1;
      } while (iVar5 < local_78);
    }
  }
  else {
    FUN_1801a1f00(param_1,param_2,param_3);
  }
  return;
}

