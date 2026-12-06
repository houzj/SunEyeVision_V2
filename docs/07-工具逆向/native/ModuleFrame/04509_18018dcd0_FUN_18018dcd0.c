
void FUN_18018dcd0(longlong *param_1,longlong *param_2,undefined8 *param_3,ulonglong param_4,
                  undefined8 *param_5)

{
  longlong lVar1;
  void *pvVar2;
  code *pcVar3;
  void *pvVar4;
  undefined1 uVar5;
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined1 local_res8 [8];
  longlong *local_res10;
  undefined8 *local_res18;
  void *local_res20;
  
  lVar1 = *param_1;
  local_res10 = param_2;
  if (param_4 != 0) {
    lVar10 = param_1[1];
    local_res18 = param_3;
    if ((ulonglong)(param_1[2] - lVar10 >> 3) < param_4) {
      lVar10 = lVar10 - lVar1 >> 3;
      if (0x1fffffffffffffffU - lVar10 < param_4) {
        std::_Xlength_error("vector<T> too long");
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      uVar8 = lVar10 + param_4;
      uVar7 = param_1[2] - lVar1 >> 3;
      if (0x1fffffffffffffff - (uVar7 >> 1) < uVar7) {
        uVar7 = 0;
      }
      else {
        uVar7 = uVar7 + (uVar7 >> 1);
      }
      if (uVar7 < uVar8) {
        uVar7 = uVar8;
      }
      local_res20 = (void *)0x0;
      if ((uVar7 != 0) &&
         ((0x1fffffffffffffff < uVar7 ||
          (local_res20 = operator_new(uVar7 * 8), local_res20 == (void *)0x0)))) {
                    /* WARNING: Subroutine does not return */
        std::_Xbad_alloc();
      }
      pvVar4 = local_res20;
      lVar10 = (longlong)local_res18 - *param_1 >> 3;
      FUN_180174540((void *)((longlong)local_res20 + lVar10 * 8),param_4,param_5,local_res8,0,
                    local_res18._0_1_);
      FUN_180174840(*param_1,local_res18,pvVar4,local_res8,0,local_res18._0_1_);
      FUN_180174840(local_res18,param_1[1],(void *)((longlong)pvVar4 + (lVar10 + param_4) * 8),
                    local_res8,0,local_res18._0_1_);
      pvVar2 = (void *)*param_1;
      lVar10 = param_1[1];
      if (pvVar2 != (void *)0x0) {
        operator_delete(pvVar2);
      }
      param_1[2] = (longlong)((longlong)pvVar4 + uVar7 * 8);
      param_1[1] = (longlong)((longlong)pvVar4 + (param_4 + (lVar10 - (longlong)pvVar2 >> 3)) * 8);
      *param_1 = (longlong)pvVar4;
    }
    else {
      uVar8 = 0;
      pvVar2 = (void *)*param_5;
      local_res18._0_1_ = SUB81(param_3,0);
      if ((ulonglong)(lVar10 - (longlong)param_3 >> 3) < param_4) {
        lVar6 = param_4 * 8;
        uVar5 = local_res18._0_1_;
        local_res20 = pvVar2;
        FUN_180174840(param_3,lVar10,param_3 + param_4,local_res8,0,uVar5,lVar6,0xfffffffffffffffe);
        FUN_180174540(param_1[1],param_4 - (param_1[1] - (longlong)local_res18 >> 3),&local_res20,
                      local_res8,0,local_res18._0_1_);
        param_1[1] = param_1[1] + lVar6;
        uVar7 = (ulonglong)((param_1[1] - lVar6) + (7 - (longlong)local_res18)) >> 3;
        if ((undefined8 *)(param_1[1] - lVar6) < local_res18) {
          uVar7 = uVar8;
        }
        if (uVar7 != 0) {
          do {
            *local_res18 = pvVar2;
            local_res18 = local_res18 + 1;
            uVar8 = uVar8 + 1;
          } while (uVar8 != uVar7);
        }
      }
      else {
        puVar9 = (undefined8 *)(lVar10 + param_4 * -8);
        uVar5 = local_res18._0_1_;
        lVar6 = FUN_180174840(puVar9,lVar10,lVar10,local_res8,0,uVar5);
        param_1[1] = lVar6;
        if (local_res18 != puVar9) {
          lVar10 = lVar10 - (longlong)puVar9;
          do {
            puVar9 = puVar9 + -1;
            *(undefined8 *)((longlong)puVar9 + lVar10) = *puVar9;
          } while (local_res18 != puVar9);
        }
        puVar9 = local_res18;
        if (local_res18 != local_res18 + param_4) {
          do {
            *puVar9 = pvVar2;
            puVar9 = puVar9 + 1;
          } while (puVar9 != local_res18 + param_4);
        }
      }
    }
  }
  *local_res10 = *param_1 + ((longlong)param_3 - lVar1 >> 3) * 8;
  return;
}

