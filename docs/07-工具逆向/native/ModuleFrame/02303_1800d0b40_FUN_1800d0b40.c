
void FUN_1800d0b40(longlong *param_1,longlong *param_2,undefined8 *param_3,ulonglong param_4,
                  undefined8 *param_5)

{
  undefined8 *puVar1;
  void *pvVar2;
  longlong lVar3;
  undefined8 uVar4;
  code *pcVar5;
  undefined1 uVar6;
  void *pvVar7;
  undefined8 *puVar8;
  longlong lVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  void *pvVar12;
  longlong lVar13;
  undefined1 local_res8 [8];
  longlong *local_res10;
  undefined8 *local_res18;
  undefined8 local_res20;
  
  lVar3 = *param_1;
  local_res10 = param_2;
  if (param_4 != 0) {
    lVar13 = param_1[1];
    local_res18 = param_3;
    if ((ulonglong)(param_1[2] - lVar13 >> 3) < param_4) {
      lVar13 = lVar13 - lVar3 >> 3;
      if (0x1fffffffffffffffU - lVar13 < param_4) {
        std::_Xlength_error("vector<T> too long");
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      pvVar7 = (void *)0x0;
      uVar11 = param_1[2] - lVar3 >> 3;
      pvVar2 = (void *)(lVar13 + param_4);
      pvVar12 = pvVar7;
      if (uVar11 <= 0x1fffffffffffffff - (uVar11 >> 1)) {
        pvVar12 = (void *)(uVar11 + (uVar11 >> 1));
      }
      if (pvVar12 < pvVar2) {
        pvVar12 = pvVar2;
      }
      if ((pvVar12 != (void *)0x0) &&
         (((void *)0x1fffffffffffffff < pvVar12 ||
          (pvVar7 = operator_new((longlong)pvVar12 * 8), pvVar7 == (void *)0x0)))) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      lVar13 = (longlong)local_res18 - *param_1 >> 3;
      FUN_1800732a0((void *)((longlong)pvVar7 + lVar13 * 8),param_4,param_5,local_res8,0,
                    local_res18._0_1_);
      FUN_18003af30(*param_1,local_res18,pvVar7,local_res8,0,local_res18._0_1_);
      FUN_18003af30(local_res18,param_1[1],(void *)((longlong)pvVar7 + (lVar13 + param_4) * 8),
                    local_res8,0,local_res18._0_1_);
      pvVar2 = (void *)*param_1;
      lVar13 = param_1[1];
      if (pvVar2 != (void *)0x0) {
        operator_delete(pvVar2);
      }
      *param_1 = (longlong)pvVar7;
      param_1[2] = (longlong)((longlong)pvVar7 + (longlong)pvVar12 * 8);
      param_1[1] = (longlong)((longlong)pvVar7 + (param_4 + (lVar13 - (longlong)pvVar2 >> 3)) * 8);
    }
    else {
      uVar11 = 0;
      uVar4 = *param_5;
      local_res18._0_1_ = SUB81(param_3,0);
      if ((ulonglong)(lVar13 - (longlong)param_3 >> 3) < param_4) {
        uVar6 = local_res18._0_1_;
        local_res20 = uVar4;
        FUN_18003af30(param_3,lVar13,param_3 + param_4,local_res8,0,uVar6);
        FUN_1800732a0(param_1[1],param_4 - (param_1[1] - (longlong)local_res18 >> 3),&local_res20,
                      local_res8,0,local_res18._0_1_);
        param_1[1] = param_1[1] + param_4 * 8;
        puVar8 = (undefined8 *)(param_1[1] + param_4 * -8);
        uVar10 = (ulonglong)((longlong)puVar8 + (7 - (longlong)local_res18)) >> 3;
        if (puVar8 < local_res18) {
          uVar10 = uVar11;
        }
        if (uVar10 != 0) {
          do {
            uVar11 = uVar11 + 1;
            *local_res18 = uVar4;
            local_res18 = local_res18 + 1;
          } while (uVar11 != uVar10);
        }
      }
      else {
        puVar8 = (undefined8 *)(lVar13 + param_4 * -8);
        uVar6 = local_res18._0_1_;
        lVar9 = FUN_18003af30(puVar8,lVar13,lVar13,local_res8,0,uVar6);
        param_1[1] = lVar9;
        if (local_res18 != puVar8) {
          lVar13 = lVar13 - (longlong)puVar8;
          do {
            puVar1 = puVar8 + -1;
            puVar8 = puVar8 + -1;
            *(undefined8 *)(lVar13 + (longlong)puVar8) = *puVar1;
          } while (local_res18 != puVar8);
        }
        puVar8 = local_res18;
        if (local_res18 != local_res18 + param_4) {
          do {
            *puVar8 = uVar4;
            puVar8 = puVar8 + 1;
          } while (puVar8 != local_res18 + param_4);
        }
      }
    }
  }
  *local_res10 = *param_1 + ((longlong)param_3 - lVar3 >> 3) * 8;
  return;
}

