
void FUN_180175aa0(_Container_base0 *param_1)

{
  _Container_base0 *p_Var1;
  _Container_base0 *p_Var2;
  _Container_base0 *p_Var3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  void *pvVar7;
  longlong *plVar8;
  ulonglong uVar9;
  undefined8 *puVar10;
  uint uVar11;
  ulonglong uVar12;
  _Container_base0 *local_48;
  undefined4 local_40;
  undefined8 local_38;
  
  local_38 = 0xfffffffffffffffe;
  uVar9 = 0;
  local_40 = 0;
  p_Var1 = param_1 + 0xf0;
  local_48 = param_1;
  if (p_Var1 != (_Container_base0 *)0x0) {
    plVar4 = *(longlong **)(param_1 + 0xf8);
    plVar8 = *(longlong **)p_Var1;
    while (plVar8 != plVar4) {
      puVar5 = (undefined8 *)*plVar8;
      plVar8 = plVar8 + 1;
      if (puVar5 != (undefined8 *)0x0) {
        (**(code **)*puVar5)(puVar5,1);
      }
    }
    *(undefined8 *)(param_1 + 0xf8) = *(undefined8 *)p_Var1;
  }
  uVar12 = uVar9;
  if (*(longlong *)(param_1 + 0x128) - *(longlong *)(param_1 + 0x120) >> 3 != 0) {
    do {
      operator_delete(*(void **)(uVar9 + *(longlong *)(param_1 + 0x120)));
      uVar11 = (int)uVar12 + 1;
      uVar9 = uVar9 + 8;
      uVar12 = (ulonglong)uVar11;
    } while ((ulonglong)(longlong)(int)uVar11 <
             (ulonglong)(*(longlong *)(param_1 + 0x128) - *(longlong *)(param_1 + 0x120) >> 3));
  }
  p_Var2 = param_1 + 0xd8;
  if (p_Var2 != (_Container_base0 *)0x0) {
    puVar5 = *(undefined8 **)(param_1 + 0xe0);
    puVar10 = *(undefined8 **)p_Var2;
    while (puVar10 != puVar5) {
      puVar6 = (undefined8 *)*puVar10;
      puVar10 = puVar10 + 1;
      if (puVar6 != (undefined8 *)0x0) {
        if (0xf < (ulonglong)puVar6[3]) {
          operator_delete((void *)*puVar6);
        }
        puVar6[3] = 0xf;
        puVar6[2] = 0;
        *(undefined1 *)puVar6 = 0;
        operator_delete(puVar6);
      }
    }
    *(undefined8 *)(param_1 + 0xe0) = *(undefined8 *)p_Var2;
  }
  p_Var3 = param_1 + 0x108;
  if (p_Var3 != (_Container_base0 *)0x0) {
    puVar5 = *(undefined8 **)(param_1 + 0x110);
    puVar10 = *(undefined8 **)p_Var3;
    while (puVar10 != puVar5) {
      pvVar7 = (void *)*puVar10;
      puVar10 = puVar10 + 1;
      if (pvVar7 != (void *)0x0) {
        FUN_180175880(pvVar7);
        operator_delete(pvVar7);
      }
    }
    *(undefined8 *)(param_1 + 0x110) = *(undefined8 *)p_Var3;
  }
  if (*(void **)(param_1 + 0x210) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x210));
    *(undefined8 *)(param_1 + 0x210) = 0;
    *(undefined8 *)(param_1 + 0x218) = 0;
    *(undefined8 *)(param_1 + 0x220) = 0;
  }
  if (*(void **)(param_1 + 0x1f8) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x1f8));
    *(undefined8 *)(param_1 + 0x1f8) = 0;
    *(undefined8 *)(param_1 + 0x200) = 0;
    *(undefined8 *)(param_1 + 0x208) = 0;
  }
  if (*(void **)(param_1 + 0x1e0) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x1e0));
    *(undefined8 *)(param_1 + 0x1e0) = 0;
    *(undefined8 *)(param_1 + 0x1e8) = 0;
    *(undefined8 *)(param_1 + 0x1f0) = 0;
  }
  if (*(void **)(param_1 + 0x1c8) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x1c8));
    *(undefined8 *)(param_1 + 0x1c8) = 0;
    *(undefined8 *)(param_1 + 0x1d0) = 0;
    *(undefined8 *)(param_1 + 0x1d8) = 0;
  }
  FUN_180191960(param_1 + 0x1b8,&local_48,**(undefined8 **)(param_1 + 0x1b8),
                *(undefined8 **)(param_1 + 0x1b8));
  operator_delete(*(void **)(param_1 + 0x1b8));
  if (*(void **)(param_1 + 0x188) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x188));
    *(undefined8 *)(param_1 + 0x188) = 0;
    *(undefined8 *)(param_1 + 400) = 0;
    *(undefined8 *)(param_1 + 0x198) = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x178);
  plVar8 = (longlong *)*plVar4;
  *plVar4 = (longlong)plVar4;
  *(longlong *)(*(longlong *)(param_1 + 0x178) + 8) = *(longlong *)(param_1 + 0x178);
  *(undefined8 *)(param_1 + 0x180) = 0;
  if (plVar8 != *(longlong **)(param_1 + 0x178)) {
    do {
      plVar4 = (longlong *)*plVar8;
      operator_delete(plVar8);
      plVar8 = plVar4;
    } while (plVar4 != (longlong *)*(longlong *)(param_1 + 0x178));
  }
  operator_delete(*(void **)(param_1 + 0x178));
  if (*(void **)(param_1 + 0x148) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x148));
    *(undefined8 *)(param_1 + 0x148) = 0;
    *(undefined8 *)(param_1 + 0x150) = 0;
    *(undefined8 *)(param_1 + 0x158) = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x138);
  plVar8 = (longlong *)*plVar4;
  *plVar4 = (longlong)plVar4;
  *(longlong *)(*(longlong *)(param_1 + 0x138) + 8) = *(longlong *)(param_1 + 0x138);
  *(undefined8 *)(param_1 + 0x140) = 0;
  if (plVar8 != *(longlong **)(param_1 + 0x138)) {
    do {
      plVar4 = (longlong *)*plVar8;
      operator_delete(plVar8);
      plVar8 = plVar4;
    } while (plVar4 != (longlong *)*(longlong *)(param_1 + 0x138));
  }
  operator_delete(*(void **)(param_1 + 0x138));
  if (*(void **)(param_1 + 0x120) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x120));
    *(undefined8 *)(param_1 + 0x120) = 0;
    *(undefined8 *)(param_1 + 0x128) = 0;
    *(undefined8 *)(param_1 + 0x130) = 0;
  }
  if (*(void **)p_Var3 != (void *)0x0) {
    operator_delete(*(void **)p_Var3);
    *(undefined8 *)p_Var3 = 0;
    *(undefined8 *)(param_1 + 0x110) = 0;
    *(undefined8 *)(param_1 + 0x118) = 0;
  }
  if (*(void **)p_Var1 != (void *)0x0) {
    operator_delete(*(void **)p_Var1);
    *(undefined8 *)p_Var1 = 0;
    *(undefined8 *)(param_1 + 0xf8) = 0;
    *(undefined8 *)(param_1 + 0x100) = 0;
  }
  if (*(void **)p_Var2 != (void *)0x0) {
    operator_delete(*(void **)p_Var2);
    *(undefined8 *)p_Var2 = 0;
    *(undefined8 *)(param_1 + 0xe0) = 0;
    *(undefined8 *)(param_1 + 0xe8) = 0;
  }
  if (*(void **)(param_1 + 0xa8) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0xa8));
    *(undefined8 *)(param_1 + 0xa8) = 0;
    *(undefined8 *)(param_1 + 0xb0) = 0;
    *(undefined8 *)(param_1 + 0xb8) = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x98);
  plVar8 = (longlong *)*plVar4;
  *plVar4 = (longlong)plVar4;
  *(longlong *)(*(longlong *)(param_1 + 0x98) + 8) = *(longlong *)(param_1 + 0x98);
  *(undefined8 *)(param_1 + 0xa0) = 0;
  if (plVar8 != *(longlong **)(param_1 + 0x98)) {
    do {
      plVar4 = (longlong *)*plVar8;
      operator_delete(plVar8);
      plVar8 = plVar4;
    } while (plVar4 != (longlong *)*(longlong *)(param_1 + 0x98));
  }
  operator_delete(*(void **)(param_1 + 0x98));
  if (*(void **)(param_1 + 0x68) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x68));
    *(undefined8 *)(param_1 + 0x68) = 0;
    *(undefined8 *)(param_1 + 0x70) = 0;
    *(undefined8 *)(param_1 + 0x78) = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x58);
  plVar8 = (longlong *)*plVar4;
  *plVar4 = (longlong)plVar4;
  *(longlong *)(*(longlong *)(param_1 + 0x58) + 8) = *(longlong *)(param_1 + 0x58);
  *(undefined8 *)(param_1 + 0x60) = 0;
  if (plVar8 != *(longlong **)(param_1 + 0x58)) {
    do {
      plVar4 = (longlong *)*plVar8;
      if (0xf < (ulonglong)plVar8[5]) {
        operator_delete((void *)plVar8[2]);
      }
      plVar8[5] = 0xf;
      plVar8[4] = 0;
      *(undefined1 *)(plVar8 + 2) = 0;
      operator_delete(plVar8);
      plVar8 = plVar4;
    } while (plVar4 != (longlong *)*(longlong *)(param_1 + 0x58));
  }
  operator_delete(*(void **)(param_1 + 0x58));
  if (*(void **)(param_1 + 0x28) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x28));
    *(undefined8 *)(param_1 + 0x28) = 0;
    *(undefined8 *)(param_1 + 0x30) = 0;
    *(undefined8 *)(param_1 + 0x38) = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x18);
  plVar8 = (longlong *)*plVar4;
  *plVar4 = (longlong)plVar4;
  *(longlong *)(*(longlong *)(param_1 + 0x18) + 8) = *(longlong *)(param_1 + 0x18);
  *(undefined8 *)(param_1 + 0x20) = 0;
  if (plVar8 != *(longlong **)(param_1 + 0x18)) {
    do {
      plVar4 = (longlong *)*plVar8;
      if (0xf < (ulonglong)plVar8[5]) {
        operator_delete((void *)plVar8[2]);
      }
      plVar8[5] = 0xf;
      plVar8[4] = 0;
      *(undefined1 *)(plVar8 + 2) = 0;
      operator_delete(plVar8);
      plVar8 = plVar4;
    } while (plVar4 != (longlong *)*(longlong *)(param_1 + 0x18));
  }
  operator_delete(*(void **)(param_1 + 0x18));
  if (*(longlong *)param_1 != 0) {
    std::_Container_base0::_Orphan_all(param_1);
    puVar5 = *(undefined8 **)(param_1 + 8);
    for (puVar10 = *(undefined8 **)param_1; puVar10 != puVar5; puVar10 = puVar10 + 4) {
      if (0xf < (ulonglong)puVar10[3]) {
        operator_delete((void *)*puVar10);
      }
      puVar10[3] = 0xf;
      puVar10[2] = 0;
      *(undefined1 *)puVar10 = 0;
    }
    operator_delete(*(void **)param_1);
    *(undefined8 *)param_1 = 0;
    *(undefined8 *)(param_1 + 8) = 0;
    *(undefined8 *)(param_1 + 0x10) = 0;
  }
  return;
}

