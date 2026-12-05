
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019cff0(longlong param_1,longlong *param_2,longlong *param_3,longlong *param_4)

{
  char cVar1;
  longlong lVar2;
  longlong *plVar3;
  longlong lVar4;
  undefined8 uVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong **pplVar11;
  longlong *plVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  uint uVar15;
  bool bVar16;
  undefined1 auStack_108 [32];
  undefined1 local_e8;
  undefined1 local_d8 [4];
  uint local_d4;
  longlong *local_d0;
  undefined8 local_c8;
  longlong *local_c0;
  longlong *local_b8 [2];
  undefined8 local_a8;
  undefined1 local_a0 [16];
  undefined1 local_90 [56];
  ulonglong local_58;
  
  if (param_2 != param_3) {
    local_a8 = 0xfffffffffffffffe;
    local_58 = DAT_1802a6230 ^ (ulonglong)auStack_108;
    local_d4 = 0;
    local_c0 = param_4;
    lVar4 = (**(code **)(*param_2 + 0xa8))(param_2);
    bVar16 = lVar4 != param_1;
    if (bVar16) {
      local_d8[0] = 0;
      uVar5 = FUN_180193b80(local_90,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x2c0);
      local_d4 = 1;
      uVar8 = *(undefined8 *)(*(longlong *)(param_1 + 8) + 8);
      plVar6 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,local_b8);
      uVar7 = *(undefined8 *)(*plVar6 + 8);
      uVar5 = FUN_180193d70(uVar5,"CHECK failed: (message1->GetReflection()) == (this): ");
      uVar5 = FUN_180193d70(uVar5,"First argument to SwapFields() (of type \"");
      uVar7 = FUN_180193cb0(uVar5,uVar7);
      uVar7 = FUN_180193d70(uVar7,
                            "\") is not compatible with this reflection object (which is for type \""
                           );
      uVar8 = FUN_180193cb0(uVar7,uVar8);
      uVar8 = FUN_180193d70(uVar8,
                            "\").  Note that the exact same class is required; not just the same descriptor."
                           );
      FUN_180193ca0(local_d8,uVar8);
    }
    uVar15 = (uint)bVar16;
    if (bVar16) {
      uVar15 = 0;
      FUN_180193c40(local_90);
    }
    lVar4 = (**(code **)(*param_3 + 0xa8))(param_3);
    if (lVar4 != param_1) {
      local_d8[0] = 0;
      uVar5 = FUN_180193b80(local_90,3,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x2c7);
      uVar15 = uVar15 | 2;
      uVar8 = *(undefined8 *)(*(longlong *)(param_1 + 8) + 8);
      local_d4 = uVar15;
      plVar6 = (longlong *)(**(code **)(*param_3 + 0xb0))(param_3,local_b8);
      uVar7 = *(undefined8 *)(*plVar6 + 8);
      uVar5 = FUN_180193d70(uVar5,"CHECK failed: (message2->GetReflection()) == (this): ");
      uVar5 = FUN_180193d70(uVar5,"Second argument to SwapFields() (of type \"");
      uVar7 = FUN_180193cb0(uVar5,uVar7);
      uVar7 = FUN_180193d70(uVar7,
                            "\") is not compatible with this reflection object (which is for type \""
                           );
      uVar8 = FUN_180193cb0(uVar7,uVar8);
      uVar8 = FUN_180193d70(uVar8,
                            "\").  Note that the exact same class is required; not just the same descriptor."
                           );
      FUN_180193ca0(local_d8,uVar8);
    }
    if ((uVar15 & 2) != 0) {
      FUN_180193c40(local_90);
    }
    uVar13 = 0;
    local_d0 = (longlong *)0x0;
    local_c8 = 0;
    plVar6 = (longlong *)FUN_180079120(&local_d0);
    plVar3 = local_c0;
    lVar4 = *local_c0;
    uVar14 = uVar13;
    local_d0 = plVar6;
    if (local_c0[1] - lVar4 >> 3 != 0) {
      do {
        lVar4 = *(longlong *)(uVar14 + lVar4);
        if (*(char *)(lVar4 + 0x44) == '\0') {
          lVar2 = *(longlong *)(lVar4 + 0x58);
          if (lVar2 == 0) {
            FUN_18019c5f0(param_1,param_2,param_3,lVar4);
            FUN_18019c8f0(param_1,param_2,param_3,lVar4);
            plVar6 = local_d0;
          }
          else {
            local_d4 = (uint)((lVar2 - *(longlong *)(*(longlong *)(lVar2 + 0x10) + 0x40)) / 0x30);
            plVar9 = (longlong *)plVar6[1];
            plVar12 = plVar6;
            if (*(char *)(plVar6[1] + 0x19) == '\0') {
              do {
                if (*(int *)((longlong)plVar9 + 0x1c) < (int)local_d4) {
                  plVar10 = (longlong *)plVar9[2];
                }
                else {
                  plVar10 = (longlong *)*plVar9;
                  plVar12 = plVar9;
                }
                plVar9 = plVar10;
              } while (*(char *)((longlong)plVar10 + 0x19) == '\0');
              if ((plVar12 == plVar6) || ((int)local_d4 < *(int *)((longlong)plVar12 + 0x1c)))
              goto LAB_18019d2ab;
              local_c0 = plVar12;
              pplVar11 = &local_c0;
            }
            else {
LAB_18019d2ab:
              local_b8[0] = plVar6;
              pplVar11 = local_b8;
            }
            if (*pplVar11 == plVar6) {
              local_e8 = DAT_1802b15e4;
              FUN_180071bb0(&local_d0,local_a0,0,&local_d4);
              FUN_18019d3c0(param_1,param_2,param_3,*(undefined8 *)(lVar4 + 0x58));
              plVar6 = local_d0;
            }
          }
        }
        else {
          FUN_1801e2eb0((longlong)param_2 + (longlong)*(int *)(param_1 + 0x34),
                        (longlong)param_3 + (longlong)*(int *)(param_1 + 0x34),
                        *(undefined4 *)(lVar4 + 0x38));
          plVar6 = local_d0;
        }
        uVar15 = (int)uVar13 + 1;
        uVar13 = (ulonglong)uVar15;
        lVar4 = *plVar3;
        uVar14 = uVar14 + 8;
      } while ((ulonglong)(longlong)(int)uVar15 < (ulonglong)(plVar3[1] - lVar4 >> 3));
    }
    cVar1 = *(char *)(plVar6[1] + 0x19);
    plVar3 = (longlong *)plVar6[1];
    while (cVar1 == '\0') {
      FUN_18003c700(&local_d0,plVar3[2]);
      plVar6 = (longlong *)*plVar3;
      operator_delete(plVar3);
      cVar1 = *(char *)((longlong)plVar6 + 0x19);
      plVar3 = plVar6;
      plVar6 = local_d0;
    }
    plVar6[1] = (longlong)plVar6;
    *local_d0 = (longlong)local_d0;
    local_d0[2] = (longlong)local_d0;
    local_c8 = 0;
    operator_delete(local_d0);
  }
  return;
}

