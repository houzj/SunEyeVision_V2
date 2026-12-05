
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_1801829a0(undefined8 *param_1,longlong *param_2,longlong *param_3,longlong param_4,
             undefined8 param_5,undefined8 *param_6)

{
  ulonglong *puVar1;
  longlong lVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong *plVar6;
  longlong lVar7;
  int iVar8;
  undefined1 auStack_f8 [32];
  undefined8 local_d8;
  longlong *local_d0;
  undefined1 local_c8 [4];
  int local_c4;
  longlong local_c0;
  undefined8 *local_b8;
  undefined8 local_b0;
  longlong local_a8;
  undefined8 *local_a0;
  undefined8 local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  ulonglong local_38;
  
  local_98 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  local_b0 = param_5;
  local_b8 = param_6;
  local_c4 = 0;
  local_a8 = param_4;
  local_a0 = param_1;
  if (param_2 == param_3) {
    iVar8 = 0;
    iVar4 = FUN_180191bd0(param_6);
    if (0 < iVar4) {
      plVar6 = (longlong *)*local_b8;
      local_c4 = *(int *)(local_a8 + 0x38);
      lVar7 = 0;
      do {
        if (*(int *)(lVar7 + *plVar6) == local_c4) {
          uVar5 = FUN_18016e4c0(local_70,"Option \"",local_b0);
          local_d8 = FUN_18001f730(&local_90,uVar5,"\" was already set.");
          FUN_180176450(*local_a0,local_a0[1] + 0x20,local_a0[2],7);
          if (0xf < local_78) {
            operator_delete((void *)CONCAT71(uStack_8f,local_90));
          }
          local_78 = 0xf;
          local_80 = 0;
          local_90 = 0;
          if (0xf < local_58) {
            operator_delete(local_70[0]);
          }
          return 0;
        }
        iVar8 = iVar8 + 1;
        lVar7 = lVar7 + 0x10;
        iVar4 = FUN_180191bd0(local_b8);
      } while (iVar8 < iVar4);
    }
  }
  else {
    local_c4 = 0;
    iVar4 = FUN_180191bd0(param_6);
    if (0 < iVar4) {
      lVar7 = 0;
      do {
        if (*(int *)(lVar7 + *(longlong *)*local_b8) == *(int *)(*param_2 + 0x38)) {
          lVar2 = lVar7 + *(longlong *)*local_b8;
          iVar4 = *(int *)(*param_2 + 0x3c);
          if (iVar4 == 10) {
            if (*(int *)(lVar2 + 4) == 4) {
              local_d0 = *(longlong **)(lVar2 + 8);
              local_d8 = local_b0;
              cVar3 = FUN_1801829a0(local_a0,param_2 + 1,param_3,local_a8);
              if (cVar3 == '\0') {
                return 0;
              }
            }
          }
          else {
            if (iVar4 != 0xb) {
              local_c8[0] = 0;
              uVar5 = FUN_180193b80(local_70,3,
                                    "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc"
                                    ,0x16e7);
              uVar5 = FUN_180193d70(uVar5,"Invalid wire type for CPPTYPE_MESSAGE: ");
              uVar5 = FUN_180193ce0(uVar5,iVar4);
              FUN_180193ca0(local_c8,uVar5);
              FUN_180193c40(local_70);
              return 0;
            }
            if (*(int *)(lVar2 + 4) == 3) {
              local_c0 = 0;
              plVar6 = *(longlong **)(lVar2 + 8);
              puVar1 = (ulonglong *)(plVar6 + 2);
              if (0xf < (ulonglong)plVar6[3]) {
                plVar6 = (longlong *)*plVar6;
              }
              cVar3 = FUN_1801a5700(&local_c0,plVar6,*puVar1 & 0xffffffff);
              if (cVar3 != '\0') {
                local_d0 = &local_c0;
                local_d8 = local_b0;
                cVar3 = FUN_1801829a0(local_a0,param_2 + 1,param_3,local_a8);
                if (cVar3 == '\0') {
                  if (local_c0 == 0) {
                    return 0;
                  }
                  FUN_1801a50f0(&local_c0);
                  return 0;
                }
              }
              if (local_c0 != 0) {
                FUN_1801a50f0(&local_c0);
              }
            }
          }
        }
        local_c4 = local_c4 + 1;
        lVar7 = lVar7 + 0x10;
        iVar4 = FUN_180191bd0(local_b8);
      } while (local_c4 < iVar4);
    }
  }
  return 1;
}

