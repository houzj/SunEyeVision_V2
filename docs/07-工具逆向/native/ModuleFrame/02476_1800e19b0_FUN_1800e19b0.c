
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_1800e19b0(longlong param_1,longlong param_2,int param_3)

{
  undefined4 uVar1;
  int iVar2;
  int *piVar3;
  char cVar4;
  undefined8 uVar5;
  longlong lVar6;
  longlong lVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong lVar10;
  undefined8 *puVar11;
  longlong lVar12;
  longlong lVar13;
  undefined1 auStack_198 [32];
  undefined4 local_178;
  undefined4 local_168;
  undefined4 local_164;
  undefined4 local_160;
  undefined **local_158;
  code *local_150;
  undefined1 local_148;
  undefined8 local_140;
  undefined **local_138;
  ulonglong local_130 [3];
  undefined8 local_118;
  int *local_110;
  longlong local_108;
  undefined8 local_100;
  int *local_f8;
  undefined8 *local_f0;
  undefined8 *local_e8;
  undefined1 local_d8;
  undefined7 uStack_d7;
  undefined8 local_c8;
  ulonglong local_c0;
  undefined1 local_b8;
  undefined7 uStack_b7;
  undefined8 local_a8;
  ulonglong local_a0;
  undefined1 local_98 [8];
  void *local_90;
  ulonglong local_78;
  undefined1 local_70 [8];
  void *local_68;
  ulonglong local_50;
  ulonglong local_48;
  
  local_140 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  local_160 = 0;
  if ((param_2 == 0) || (param_3 < 1)) {
    lVar10 = 0xe0000001;
  }
  else {
    FUN_18006f040(param_1 + 0x150);
    FUN_18006f040(param_1 + 0x160);
    lVar12 = 0;
    local_138 = framework::ProcedureConfig::vftable;
    local_130[0] = 0;
    local_130[2] = 0;
    local_118 = 0;
    local_110 = (int *)0x0;
    local_108 = 0;
    local_100 = 0;
    local_f8 = (int *)0x0;
    if (DAT_1802b15f0 != 2) {
      local_158 = google::protobuf::internal::FunctionClosure0::vftable;
      local_150 = FUN_18019ddf0;
      local_148 = 0;
      FUN_18016e380(&DAT_1802b15f0,&local_158);
      FUN_180193c30(&local_158);
    }
    local_130[1] = 0;
    local_f0 = DAT_1802b15e8;
    local_e8 = DAT_1802b15e8;
    cVar4 = FUN_1801a47e0(&local_138,param_2,param_3);
    if (cVar4 == '\0') {
      cVar4 = FUN_18001dbc0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        local_178 = 0x4a0;
        FUN_180015b40(uVar5,4,"[%s@%d] Parse procedure config data failed, maybe data error",
                      "CProcedure::ImportIOData");
      }
      puVar11 = local_f0;
      local_138 = framework::ProcedureConfig::vftable;
      if ((local_f0 != DAT_1802b15e8) && (local_f0 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)local_f0[3]) {
          operator_delete((void *)*local_f0);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
        operator_delete(puVar11);
      }
      puVar11 = local_e8;
      local_f0 = (undefined8 *)0x0;
      if ((local_e8 != DAT_1802b15e8) && (local_e8 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)local_e8[3]) {
          operator_delete((void *)*local_e8);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
        operator_delete(puVar11);
      }
      local_e8 = (undefined8 *)0x0;
      FUN_180006b00(&local_108);
      FUN_180006b00(local_130 + 2);
      FUN_180001b70(local_130);
      lVar10 = 0xe0000018;
    }
    else {
      lVar13 = (longlong)(int)local_118;
      lVar10 = 0;
      if (0 < lVar13) {
        do {
          uVar1 = *(undefined4 *)(*(longlong *)(local_110 + lVar10 * 2 + 2) + 0x20);
          local_a0 = 0xf;
          local_a8 = 0;
          local_b8 = 0;
          FUN_180006470(&local_b8,*(undefined8 *)(*(longlong *)(local_110 + lVar10 * 2 + 2) + 0x18),
                        0,0xffffffffffffffff);
          local_164 = uVar1;
          FUN_1800e2c90(local_70,&local_164,&local_b8);
          lVar9 = *(longlong *)(param_1 + 0x150);
          lVar6 = FUN_180072870();
          if (*(longlong *)(param_1 + 0x158) == 0x492492492492491) {
            std::_Xlength_error("list<T> too long");
            break;
          }
          *(longlong *)(param_1 + 0x158) = *(longlong *)(param_1 + 0x158) + 1;
          *(longlong *)(lVar9 + 8) = lVar6;
          **(longlong **)(lVar6 + 8) = lVar6;
          if (0xf < local_50) {
            operator_delete(local_68);
          }
          if (0xf < local_a0) {
            operator_delete((void *)CONCAT71(uStack_b7,local_b8));
          }
          lVar10 = lVar10 + 1;
        } while (lVar10 < lVar13);
      }
      lVar13 = 0;
      lVar9 = (longlong)(int)local_100;
      lVar10 = lVar13;
      if (0 < lVar9) {
        do {
          uVar1 = *(undefined4 *)(*(longlong *)(local_f8 + lVar10 * 2 + 2) + 0x20);
          local_c0 = 0xf;
          local_c8 = 0;
          local_d8 = 0;
          FUN_180006470(&local_d8,*(undefined8 *)(*(longlong *)(local_f8 + lVar10 * 2 + 2) + 0x18),0
                        ,0xffffffffffffffff);
          local_168 = uVar1;
          FUN_1800e2c90(local_98,&local_168,&local_d8);
          lVar6 = *(longlong *)(param_1 + 0x160);
          lVar7 = FUN_180072870();
          if (*(longlong *)(param_1 + 0x168) == 0x492492492492491) {
            std::_Xlength_error("list<T> too long");
            break;
          }
          *(longlong *)(param_1 + 0x168) = *(longlong *)(param_1 + 0x168) + 1;
          *(longlong *)(lVar6 + 8) = lVar7;
          **(longlong **)(lVar7 + 8) = lVar7;
          if (0xf < local_78) {
            operator_delete(local_90);
          }
          if (0xf < local_c0) {
            operator_delete((void *)CONCAT71(uStack_d7,local_d8));
          }
          lVar10 = lVar10 + 1;
        } while (lVar10 < lVar9);
      }
      puVar11 = local_f0;
      if (0xf < (ulonglong)local_f0[3]) {
        puVar11 = (undefined8 *)*local_f0;
      }
      FUN_1800e20b0(param_1,"DynamicInData",puVar11,local_f0[2] & 0xffffffff);
      puVar11 = local_e8;
      if (0xf < (ulonglong)local_e8[3]) {
        puVar11 = (undefined8 *)*local_e8;
      }
      FUN_1800e20b0(param_1,"DynamicOutData",puVar11,local_e8[2] & 0xffffffff);
      puVar11 = local_f0;
      local_138 = framework::ProcedureConfig::vftable;
      if ((local_f0 != DAT_1802b15e8) && (local_f0 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)local_f0[3]) {
          operator_delete((void *)*local_f0);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
        operator_delete(puVar11);
      }
      puVar11 = local_e8;
      local_f0 = (undefined8 *)0x0;
      if ((local_e8 != DAT_1802b15e8) && (local_e8 != (undefined8 *)0x0)) {
        if (0xf < (ulonglong)local_e8[3]) {
          operator_delete((void *)*local_e8);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
        operator_delete(puVar11);
      }
      piVar3 = local_f8;
      local_e8 = (undefined8 *)0x0;
      if ((local_f8 != (int *)0x0) && (local_108 == 0)) {
        iVar2 = *local_f8;
        lVar10 = lVar13;
        if (0 < (longlong)iVar2) {
          do {
            puVar11 = *(undefined8 **)(piVar3 + lVar10 * 2 + 2);
            if (puVar11 != (undefined8 *)0x0) {
              (**(code **)*puVar11)(puVar11,1);
            }
            lVar10 = lVar10 + 1;
          } while (lVar10 < iVar2);
        }
        operator_delete__(local_f8);
      }
      piVar3 = local_110;
      local_f8 = (int *)0x0;
      if ((local_110 != (int *)0x0) && (local_130[2] == 0)) {
        iVar2 = *local_110;
        if (0 < (longlong)iVar2) {
          do {
            puVar11 = *(undefined8 **)(piVar3 + lVar13 * 2 + 2);
            if (puVar11 != (undefined8 *)0x0) {
              (**(code **)*puVar11)(puVar11,1);
            }
            lVar13 = lVar13 + 1;
          } while (lVar13 < iVar2);
        }
        operator_delete__(local_110);
      }
      local_110 = (int *)0x0;
      lVar10 = 0;
      if ((((local_130[0] & 1) != 0) &&
          (plVar8 = (longlong *)(local_130[0] & 0xfffffffffffffffe), lVar10 = lVar12, plVar8[1] == 0
          )) && (plVar8 != (longlong *)0x0)) {
        if (*plVar8 != 0) {
          FUN_1801a50f0(plVar8);
        }
        operator_delete(plVar8);
      }
    }
  }
  return lVar10;
}

