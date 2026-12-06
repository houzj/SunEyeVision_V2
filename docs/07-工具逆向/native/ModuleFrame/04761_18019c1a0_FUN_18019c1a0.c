
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019c1a0(longlong *param_1,longlong *param_2,longlong *param_3)

{
  undefined4 uVar1;
  int iVar2;
  int iVar3;
  longlong *plVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong lVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  undefined4 *puVar14;
  longlong lVar15;
  uint uVar16;
  bool bVar17;
  undefined1 auStack_b8 [32];
  undefined1 local_98 [4];
  uint local_94;
  undefined8 local_90;
  undefined1 local_88 [16];
  undefined1 local_78 [56];
  ulonglong local_40;
  
  if (param_2 != param_3) {
    local_90 = 0xfffffffffffffffe;
    local_40 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
    uVar12 = 0;
    local_94 = 0;
    plVar4 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
    bVar17 = plVar4 != param_1;
    if (bVar17) {
      local_98[0] = 0;
      uVar5 = FUN_180193b80(local_78,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x27f);
      local_94 = 1;
      uVar7 = *(undefined8 *)(param_1[1] + 8);
      plVar4 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_88);
      uVar6 = *(undefined8 *)(*plVar4 + 8);
      uVar5 = FUN_180193d70(uVar5,"CHECK failed: (message1->GetReflection()) == (this): ");
      uVar5 = FUN_180193d70(uVar5,"First argument to Swap() (of type \"");
      uVar6 = FUN_180193cb0(uVar5,uVar6);
      uVar6 = FUN_180193d70(uVar6,
                            "\") is not compatible with this reflection object (which is for type \""
                           );
      uVar7 = FUN_180193cb0(uVar6,uVar7);
      uVar7 = FUN_180193d70(uVar7,
                            "\").  Note that the exact same class is required; not just the same descriptor."
                           );
      FUN_180193ca0(local_98,uVar7);
    }
    uVar16 = (uint)bVar17;
    if (bVar17) {
      uVar16 = 0;
      FUN_180193c40(local_78);
    }
    plVar4 = (longlong *)(**(code **)(*param_3 + 0xa8))(param_3);
    if (plVar4 != param_1) {
      local_98[0] = 0;
      uVar5 = FUN_180193b80(local_78,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x286);
      uVar16 = uVar16 | 2;
      uVar7 = *(undefined8 *)(param_1[1] + 8);
      local_94 = uVar16;
      plVar4 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,local_88);
      uVar6 = *(undefined8 *)(*plVar4 + 8);
      uVar5 = FUN_180193d70(uVar5,"CHECK failed: (message2->GetReflection()) == (this): ");
      uVar5 = FUN_180193d70(uVar5,"Second argument to Swap() (of type \"");
      uVar6 = FUN_180193cb0(uVar5,uVar6);
      uVar6 = FUN_180193d70(uVar6,
                            "\") is not compatible with this reflection object (which is for type \""
                           );
      uVar7 = FUN_180193cb0(uVar6,uVar7);
      uVar7 = FUN_180193d70(uVar7,
                            "\").  Note that the exact same class is required; not just the same descriptor."
                           );
      FUN_180193ca0(local_98,uVar7);
    }
    if ((uVar16 & 2) != 0) {
      FUN_180193c40(local_78);
    }
    iVar2 = (int)param_1[7];
    lVar11 = (longlong)iVar2;
    uVar13 = uVar12;
    if (iVar2 != -1) {
      if ((int)param_1[6] == -1) {
        if ((*(byte *)(lVar11 + (longlong)param_2) & 1) == 0) {
          uVar13 = *(ulonglong *)(lVar11 + (longlong)param_2) & 0xfffffffffffffffe;
        }
        else {
          uVar13 = *(ulonglong *)
                    ((*(ulonglong *)(lVar11 + (longlong)param_2) & 0xfffffffffffffffe) + 8);
        }
      }
      else {
        uVar13 = *(ulonglong *)(lVar11 + (longlong)param_2);
      }
    }
    uVar8 = uVar12;
    if (((iVar2 != -1) &&
        (uVar8 = *(ulonglong *)(lVar11 + (longlong)param_3), (int)param_1[6] == -1)) &&
       (uVar8 = *(ulonglong *)(lVar11 + (longlong)param_3) & 0xfffffffffffffffe,
       (*(byte *)(lVar11 + (longlong)param_3) & 1) != 0)) {
      uVar8 = *(ulonglong *)(uVar8 + 8);
    }
    if (uVar13 == uVar8) {
      iVar2 = (int)param_1[5];
      if (iVar2 != -1) {
        puVar14 = (undefined4 *)((longlong)iVar2 + (longlong)param_2);
        iVar3 = *(int *)(param_1[1] + 0x2c) + 0x1f;
        iVar3 = (int)(iVar3 + (iVar3 >> 0x1f & 0x1fU)) >> 5;
        lVar11 = (longlong)iVar3;
        if (0 < iVar3) {
          lVar15 = (longlong)param_3 + ((longlong)iVar2 - (longlong)puVar14);
          do {
            uVar1 = *puVar14;
            *puVar14 = *(undefined4 *)(lVar15 + (longlong)puVar14);
            *(undefined4 *)(lVar15 + (longlong)puVar14) = uVar1;
            puVar14 = puVar14 + 1;
            lVar11 = lVar11 + -1;
          } while (lVar11 != 0);
        }
      }
      lVar11 = param_1[1];
      uVar13 = uVar12;
      uVar8 = uVar12;
      if (0 < *(int *)(lVar11 + 0x2c)) {
        do {
          if (*(longlong *)(*(longlong *)(lVar11 + 0x30) + uVar13 + 0x58) == 0) {
            FUN_18019c8f0(param_1,param_2,param_3);
          }
          uVar16 = (int)uVar8 + 1;
          lVar11 = param_1[1];
          uVar13 = uVar13 + 0x90;
          uVar8 = (ulonglong)uVar16;
        } while ((int)uVar16 < *(int *)(lVar11 + 0x2c));
      }
      lVar11 = param_1[1];
      if (0 < *(int *)(lVar11 + 0x38)) {
        do {
          FUN_18019d3c0(param_1,param_2,param_3,
                        (longlong)(int)uVar12 * 0x30 + *(longlong *)(lVar11 + 0x40));
          uVar16 = (int)uVar12 + 1;
          uVar12 = (ulonglong)uVar16;
          lVar11 = param_1[1];
        } while ((int)uVar16 < *(int *)(lVar11 + 0x38));
      }
      iVar2 = *(int *)((longlong)param_1 + 0x34);
      if (iVar2 != -1) {
        FUN_1801e2aa0((longlong)iVar2 + (longlong)param_2,(longlong)iVar2 + (longlong)param_3);
      }
      puVar9 = (undefined8 *)(**(code **)(*param_1 + 0x10))(param_1,param_3);
      puVar10 = (undefined8 *)(**(code **)(*param_1 + 0x10))(param_1,param_2);
      uVar7 = *puVar10;
      *puVar10 = *puVar9;
      *puVar9 = uVar7;
    }
    else {
      if (iVar2 != -1) {
        if ((int)param_1[6] == -1) {
          if ((*(byte *)(lVar11 + (longlong)param_2) & 1) == 0) {
            uVar12 = *(ulonglong *)(lVar11 + (longlong)param_2) & 0xfffffffffffffffe;
          }
          else {
            uVar12 = *(ulonglong *)
                      ((*(ulonglong *)(lVar11 + (longlong)param_2) & 0xfffffffffffffffe) + 8);
          }
        }
        else {
          uVar12 = *(ulonglong *)(lVar11 + (longlong)param_2);
        }
      }
      plVar4 = (longlong *)(**(code **)(*param_2 + 0x10))(param_2,uVar12);
      (**(code **)(*plVar4 + 0x88))(plVar4,param_2);
      (**(code **)(*param_2 + 0x80))(param_2,param_3);
      (**(code **)(*param_3 + 0x80))(param_3,plVar4);
      lVar11 = (longlong)(int)param_1[7];
      if ((int)param_1[7] != -1) {
        if ((int)param_1[6] == -1) {
          if ((*(byte *)(lVar11 + (longlong)param_2) & 1) == 0) {
            uVar12 = *(ulonglong *)(lVar11 + (longlong)param_2) & 0xfffffffffffffffe;
          }
          else {
            uVar12 = *(ulonglong *)
                      ((*(ulonglong *)(lVar11 + (longlong)param_2) & 0xfffffffffffffffe) + 8);
          }
        }
        else {
          uVar12 = *(ulonglong *)(lVar11 + (longlong)param_2);
        }
        if (uVar12 != 0) {
          return;
        }
      }
      (**(code **)*plVar4)(plVar4,1);
    }
  }
  return;
}

