
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_1800a7a00(longlong param_1,longlong *param_2,uint *param_3)

{
  uint uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  longlong lVar4;
  void *pvVar5;
  ulonglong uVar6;
  char cVar7;
  int iVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  longlong *plVar12;
  int iVar13;
  longlong *plVar14;
  bool bVar15;
  undefined1 auStack_1b8 [32];
  undefined4 local_198;
  undefined4 local_190;
  undefined8 local_188;
  longlong *local_180;
  longlong *local_178;
  undefined8 *local_170;
  int local_168;
  longlong local_160;
  undefined4 local_158;
  uint *local_150;
  undefined8 local_148;
  void *local_140 [3];
  ulonglong local_128;
  void *local_120 [3];
  ulonglong local_108;
  void *local_100 [3];
  ulonglong local_e8;
  void *local_e0 [3];
  ulonglong local_c8;
  void *local_c0 [3];
  ulonglong local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  void *local_80 [3];
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_148 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_1b8;
  iVar13 = 0;
  local_168 = 0;
  puVar2 = (undefined8 *)*param_2;
  puVar3 = (undefined8 *)*puVar2;
  local_150 = param_3;
  local_160 = param_1;
  do {
    if (puVar3 == puVar2) {
      return iVar13;
    }
    local_158 = *(undefined4 *)(puVar3 + 2);
    plVar14 = puVar3 + 3;
    bVar15 = *(int *)((longlong)puVar3 + 0x14) == 1;
    switch(local_158) {
    case 1:
      if (bVar15) {
        (**(code **)(*(longlong *)puVar3[7] + 8))();
      }
      iVar8 = FUN_180013450(param_1 + 0x128,puVar3 + 2);
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_100,iVar8);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar12 = (longlong *)*plVar14;
        }
        uVar11 = FUN_18001db50();
        param_1 = local_160;
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x605;
        local_180 = plVar12;
        local_178 = plVar9;
        FUN_180015b40(uVar11,0,"[%s@%d] ##[Group %d]## [cache=%llu] (int, %s), return %s",
                      "CGroupNode::ProcessGroupOutputV44");
        pvVar5 = local_100[0];
        uVar6 = local_e8;
joined_r0x0001800a7cae:
        if (0xf < uVar6) {
          operator_delete(pvVar5);
        }
      }
      break;
    case 2:
      if (bVar15) {
        (**(code **)(*(longlong *)puVar3[9] + 8))();
      }
      iVar8 = FUN_1800139f0(param_1 + 0x128,puVar3 + 2);
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_140,iVar8);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar12 = (longlong *)*plVar14;
        }
        uVar11 = FUN_18001db50();
        param_1 = local_160;
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x60a;
        local_180 = plVar12;
        local_178 = plVar9;
        FUN_180015b40(uVar11,0,"[%s@%d] ##[Group %d]## [cache=%llu]  (float, %s), return %s",
                      "CGroupNode::ProcessGroupOutputV44");
        pvVar5 = local_140[0];
        uVar6 = local_128;
        goto joined_r0x0001800a7cae;
      }
      break;
    case 3:
      if (bVar15) {
        (**(code **)(*(longlong *)puVar3[0xb] + 8))();
      }
      iVar8 = FUN_180013fa0(param_1 + 0x128,puVar3 + 2);
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_c0,iVar8);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar12 = (longlong *)*plVar14;
        }
        uVar11 = FUN_18001db50();
        param_1 = local_160;
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x614;
        local_180 = plVar12;
        local_178 = plVar9;
        FUN_180015b40(uVar11,0,"[%s@%d] ##[Group %d]## [cache=%llu] string, %s), return %s",
                      "CGroupNode::ProcessGroupOutputV44");
        pvVar5 = local_c0[0];
        uVar6 = local_a8;
        goto joined_r0x0001800a7cae;
      }
      break;
    case 4:
      (**(code **)(*(longlong *)puVar3[0xd] + 8))();
      iVar8 = FUN_1800145f0(param_1 + 0x128,puVar3 + 2);
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_120,iVar8);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar12 = (longlong *)*plVar14;
        }
        uVar11 = FUN_18001db50();
        param_1 = local_160;
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x619;
        local_180 = plVar12;
        local_178 = plVar9;
        FUN_180015b40(uVar11,0,"[%s@%d] ##[Group %d]## [cache=%llu] (image, %s), return %s",
                      "CGroupNode::ProcessGroupOutputV44");
        pvVar5 = local_120[0];
        uVar6 = local_108;
        goto joined_r0x0001800a7cae;
      }
      break;
    case 5:
      (**(code **)(*(longlong *)puVar3[0xf] + 8))();
      iVar8 = FUN_180014ae0(param_1 + 0x128,puVar3 + 2);
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_e0,iVar8);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar12 = (longlong *)*plVar14;
        }
        uVar11 = FUN_18001db50();
        param_1 = local_160;
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x61e;
        local_180 = plVar12;
        local_178 = plVar9;
        FUN_180015b40(uVar11,0,"[%s@%d] ##[Group %d]## [cache=%llu] (pointset, %s), return %s",
                      "CGroupNode::ProcessGroupOutputV44");
        pvVar5 = local_e0[0];
        uVar6 = local_c8;
        goto joined_r0x0001800a7cae;
      }
      break;
    case 6:
      if (bVar15) {
        (**(code **)(*(longlong *)puVar3[0x11] + 8))();
      }
      iVar8 = FUN_180014fd0(param_1 + 0x128,puVar3 + 2);
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_a0,iVar8);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar12 = (longlong *)*plVar14;
        }
        uVar11 = FUN_18001db50();
        param_1 = local_160;
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x623;
        local_180 = plVar12;
        local_178 = plVar9;
        FUN_180015b40(uVar11,0,"[%s@%d] ##[Group %d]## [cache=%llu] (bytearray, %s), return %s",
                      "CGroupNode::ProcessGroupOutputV44");
        pvVar5 = local_a0[0];
        uVar6 = local_88;
        goto joined_r0x0001800a7cae;
      }
      break;
    case 7:
      if (bVar15) {
        (**(code **)(*(longlong *)puVar3[9] + 8))();
      }
      iVar8 = FUN_180015440(param_1 + 0x128,puVar3 + 2);
      cVar7 = FUN_18001dbc0(0);
      if (cVar7 != '\0') {
        plVar9 = (longlong *)FUN_18008f870(local_80,iVar8);
        if (0xf < (ulonglong)plVar9[3]) {
          plVar9 = (longlong *)*plVar9;
        }
        plVar12 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar12 = (longlong *)*plVar14;
        }
        uVar11 = FUN_18001db50();
        param_1 = local_160;
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x60f;
        local_180 = plVar12;
        local_178 = plVar9;
        FUN_180015b40(uVar11,0,"[%s@%d] ##[Group %d]## [cache=%llu]  (float, %s), return %s",
                      "CGroupNode::ProcessGroupOutputV44");
        pvVar5 = local_80[0];
        uVar6 = local_68;
        goto joined_r0x0001800a7cae;
      }
      break;
    default:
      iVar8 = -0x1fffffff;
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        puVar10 = (undefined8 *)FUN_18008f870(local_60,0xe0000001);
        if (0xf < (ulonglong)puVar10[3]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        plVar9 = plVar14;
        if (0xf < (ulonglong)puVar3[6]) {
          plVar9 = (longlong *)*plVar14;
        }
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = 0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        param_1 = local_160;
        local_180 = (longlong *)CONCAT44(local_180._4_4_,local_158);
        local_188 = *(undefined8 *)(local_160 + 0xf8);
        local_190 = *(undefined4 *)(local_160 + 0x2c);
        local_198 = 0x627;
        local_178 = plVar9;
        local_170 = puVar10;
        FUN_180015b40(&DAT_1802b2230,4,
                      "[%s@%d] ##[Group %d]## [cache=%llu] unknown [%d] for field name[%s], return %s"
                      ,"CGroupNode::ProcessGroupOutputV44");
        if (0xf < local_48) {
          operator_delete(local_60[0]);
        }
      }
      goto LAB_1800a8091;
    }
    iVar13 = local_168;
    if (iVar8 != 0) {
LAB_1800a8091:
      iVar13 = local_168;
      if (local_168 == 0) {
        cVar7 = FUN_18001dbc0(1);
        if (cVar7 != '\0') {
          plVar9 = plVar14;
          if (0xf < (ulonglong)puVar3[6]) {
            plVar9 = (longlong *)*plVar14;
          }
          uVar11 = FUN_18001db50();
          local_170 = (undefined8 *)CONCAT44(local_170._4_4_,iVar8);
          local_180 = (longlong *)CONCAT44(local_180._4_4_,local_158);
          local_188 = *(undefined8 *)(param_1 + 0xf8);
          local_190 = *(undefined4 *)(param_1 + 0x2c);
          local_198 = 0x62e;
          local_178 = plVar9;
          FUN_180015b40(uVar11,1,"[%s@%d] ##[Group %d]## [cache=%llu] prepare %d (%s), return %x",
                        "CGroupNode::ProcessGroupOutputV44");
        }
        iVar13 = local_168;
        if (((*(int *)(puVar3 + 0x15) == 3) && (lVar4 = puVar3[0x2e], lVar4 != 0)) &&
           ((uVar1 = *(uint *)(lVar4 + 0x84), 6 < uVar1 || ((0x75U >> (uVar1 & 0x1f) & 1) == 0)))) {
          iVar13 = *(int *)(lVar4 + 0x7c);
          *local_150 = uVar1;
          local_168 = iVar13;
          cVar7 = FUN_18001dbc0(2);
          if (cVar7 != '\0') {
            if (0xf < (ulonglong)puVar3[6]) {
              plVar14 = (longlong *)*plVar14;
            }
            uVar11 = FUN_18001db50();
            local_170 = (undefined8 *)CONCAT44(local_170._4_4_,iVar13);
            local_178 = (longlong *)CONCAT44(local_178._4_4_,uVar1);
            local_188 = CONCAT44(local_188._4_4_,local_158);
            local_190 = *(undefined4 *)(param_1 + 0x2c);
            local_198 = 0x63d;
            local_180 = plVar14;
            FUN_180015b40(uVar11,2,
                          "[%s@%d] ##[Group %d]## prepare %d (%s), sub module last workstatus %d, err[%x]"
                          ,"CGroupNode::ProcessGroupOutputV44");
          }
        }
      }
    }
    puVar3 = (undefined8 *)*puVar3;
  } while( true );
}

