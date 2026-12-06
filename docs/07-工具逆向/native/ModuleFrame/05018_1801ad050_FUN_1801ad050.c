
void FUN_1801ad050(longlong *param_1,longlong *param_2,undefined8 *param_3,ulonglong param_4,
                  undefined8 *param_5)

{
  size_t _Size;
  void *_Memory;
  longlong *plVar1;
  code *pcVar2;
  undefined1 uVar3;
  void *pvVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  longlong *local_res8;
  longlong *local_res10;
  undefined8 *local_res18;
  void *local_res20;
  undefined8 uVar11;
  undefined1 local_40 [8];
  
  uVar11 = 0xfffffffffffffffe;
  lVar8 = *param_1;
  lVar9 = (longlong)param_3 - lVar8;
  local_res10 = param_2;
  if (param_4 != 0) {
    lVar10 = param_1[1];
    local_res8 = param_1;
    local_res18 = param_3;
    if ((ulonglong)(param_1[2] - lVar10 >> 3) < param_4) {
      lVar10 = lVar10 - lVar8 >> 3;
      if (-lVar10 - 1U < param_4) {
        std::_Xlength_error("vector<T> too long");
        pcVar2 = (code *)swi(3);
        (*pcVar2)();
        return;
      }
      uVar7 = param_4 + lVar10;
      uVar5 = param_1[2] - lVar8 >> 3;
      if (-(uVar5 >> 1) - 1 < uVar5) {
        uVar5 = 0;
      }
      else {
        uVar5 = uVar5 + (uVar5 >> 1);
      }
      if (uVar5 < uVar7) {
        uVar5 = uVar7;
      }
      _Size = uVar5 * 8;
      if (param_1[3] == 0) {
        pvVar4 = malloc(_Size);
      }
      else {
        pvVar4 = (void *)FUN_1801a7550(param_1[3],_Size);
        param_3 = local_res18;
      }
      lVar8 = (longlong)param_3 - *param_1 >> 3;
      local_res20 = pvVar4;
      FUN_1801ad3d0(param_1,(void *)((longlong)pvVar4 + lVar8 * 8),param_4,param_5);
      FUN_1801a8000(*param_1,local_res18,pvVar4,local_40,0,local_res18._0_1_,uVar11);
      FUN_1801a8000(local_res18,param_1[1],(void *)((longlong)pvVar4 + (lVar8 + param_4) * 8),
                    local_40,0,local_res18._0_1_);
      _Memory = (void *)*param_1;
      lVar8 = param_1[1];
      if ((_Memory != (void *)0x0) && (param_1[3] == 0)) {
        free(_Memory);
      }
      param_1[2] = (longlong)(_Size + (longlong)pvVar4);
      param_1[1] = (longlong)((longlong)pvVar4 + (param_4 + (lVar8 - (longlong)_Memory >> 3)) * 8);
      *param_1 = (longlong)pvVar4;
    }
    else {
      uVar5 = 0;
      plVar1 = (longlong *)*param_5;
      local_res18._0_1_ = SUB81(param_3,0);
      if ((ulonglong)(lVar10 - (longlong)param_3 >> 3) < param_4) {
        local_res20 = (void *)(param_4 * 8);
        local_res8 = plVar1;
        uVar3 = local_res18._0_1_;
        FUN_1801a8000(param_3,lVar10,param_3 + param_4,local_40,0,uVar3,0xfffffffffffffffe);
        FUN_1801a7fd0(param_1[1],param_4 - (param_1[1] - (longlong)local_res18 >> 3),&local_res8,
                      local_40,0,local_res18._0_1_);
        param_1[1] = param_1[1] + (longlong)local_res20;
        uVar7 = (ulonglong)((param_1[1] - (longlong)local_res20) + (7 - (longlong)local_res18)) >> 3
        ;
        if ((undefined8 *)(param_1[1] - (longlong)local_res20) < local_res18) {
          uVar7 = uVar5;
        }
        if (uVar7 != 0) {
          do {
            *local_res18 = plVar1;
            local_res18 = local_res18 + 1;
            uVar5 = uVar5 + 1;
          } while (uVar5 != uVar7);
        }
      }
      else {
        puVar6 = (undefined8 *)(lVar10 + param_4 * -8);
        uVar3 = local_res18._0_1_;
        lVar8 = FUN_1801a8000(puVar6,lVar10,lVar10,&local_res8,0,uVar3,0xfffffffffffffffe);
        param_1[1] = lVar8;
        if (local_res18 != puVar6) {
          lVar10 = lVar10 - (longlong)puVar6;
          do {
            puVar6 = puVar6 + -1;
            *(undefined8 *)((longlong)puVar6 + lVar10) = *puVar6;
          } while (local_res18 != puVar6);
        }
        puVar6 = local_res18;
        if (local_res18 != local_res18 + param_4) {
          do {
            *puVar6 = plVar1;
            puVar6 = puVar6 + 1;
          } while (puVar6 != local_res18 + param_4);
        }
      }
    }
  }
  *local_res10 = *param_1 + (lVar9 >> 3) * 8;
  return;
}

