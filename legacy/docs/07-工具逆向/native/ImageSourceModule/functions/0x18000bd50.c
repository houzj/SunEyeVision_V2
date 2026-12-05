// rea decompile_all
// name: FUN_18000bd50
// address: 0x18000bd50
// body: available
// range: 0x18000bd50-0x18000bf04 inclusive
// range: 0x18000bf06-0x18000c088 inclusive
// range: 0x18000c090-0x18000c1e6 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000be07 with no resolved callee; its no-return basis is unknown.; Ghidra Listing reports a terminal call at 0x18000beff to EXTERNAL:0xc3 MSVCP120.DLL::std::_Xbad_alloc (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


longlong *
FUN_18000bd50(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 param_4,
             undefined8 *param_5)

{
  void *pvVar1;
  code *pcVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  longlong *plVar7;
  ulonglong uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  undefined8 local_338 [98];
  
  puVar9 = (undefined8 *)param_1[1];
  lVar16 = (longlong)param_3 - *param_1;
  lVar15 = param_1[2] - (longlong)puVar9 >> 0x3f;
  if ((param_1[2] - (longlong)puVar9) / 0x310 + lVar15 == lVar15) {
    lVar15 = ((longlong)puVar9 - *param_1) / 0x310;
    if (lVar15 == 0x5397829cbc14e5) {
      std::_Xlength_error("vector<T> too long");
      pcVar2 = (code *)swi(3);
      plVar7 = (longlong *)(*pcVar2)();
      return plVar7;
    }
    uVar8 = FUN_18000c1f0(param_1,lVar15 + 1);
    puVar9 = (undefined8 *)0x0;
    if ((uVar8 != 0) &&
       ((0x5397829cbc14e5 < uVar8 ||
        (puVar9 = operator_new(uVar8 * 0x310), puVar9 == (undefined8 *)0x0)))) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    lVar15 = ((longlong)param_3 - *param_1) / 0x310;
    FUN_18000c460(puVar9 + lVar15 * 0x62,1,param_5);
    FUN_18000c4f0((undefined8 *)*param_1,param_3,puVar9);
    FUN_18000c4f0(param_3,(undefined8 *)param_1[1],puVar9 + (lVar15 + 1) * 0x62);
    pvVar1 = (void *)*param_1;
    lVar15 = param_1[1];
    if (pvVar1 != (void *)0x0) {
      operator_delete(pvVar1);
    }
    *param_1 = (longlong)puVar9;
    param_1[2] = (longlong)(puVar9 + uVar8 * 0x62);
    param_1[1] = (longlong)(puVar9 + ((lVar15 - (longlong)pvVar1) / 0x310 + 1) * 0x62);
  }
  else {
    lVar15 = (longlong)puVar9 - (longlong)param_3 >> 0x3f;
    lVar14 = 6;
    puVar11 = local_338;
    if (((longlong)puVar9 - (longlong)param_3) / 0x310 + lVar15 == lVar15) {
      do {
        puVar12 = puVar11;
        puVar10 = param_5;
        uVar3 = puVar10[1];
        uVar4 = puVar10[2];
        uVar5 = puVar10[3];
        *puVar12 = *puVar10;
        puVar12[1] = uVar3;
        uVar3 = puVar10[4];
        uVar6 = puVar10[5];
        puVar12[2] = uVar4;
        puVar12[3] = uVar5;
        uVar4 = puVar10[6];
        uVar5 = puVar10[7];
        puVar12[4] = uVar3;
        puVar12[5] = uVar6;
        uVar3 = puVar10[8];
        uVar6 = puVar10[9];
        puVar12[6] = uVar4;
        puVar12[7] = uVar5;
        uVar4 = puVar10[10];
        uVar5 = puVar10[0xb];
        puVar12[8] = uVar3;
        puVar12[9] = uVar6;
        uVar3 = puVar10[0xc];
        uVar6 = puVar10[0xd];
        puVar12[10] = uVar4;
        puVar12[0xb] = uVar5;
        uVar4 = puVar10[0xe];
        uVar5 = puVar10[0xf];
        puVar12[0xc] = uVar3;
        puVar12[0xd] = uVar6;
        puVar12[0xe] = uVar4;
        puVar12[0xf] = uVar5;
        lVar14 = lVar14 + -1;
        param_5 = puVar10 + 0x10;
        puVar11 = puVar12 + 0x10;
      } while (lVar14 != 0);
      uVar3 = puVar10[0x11];
      puVar12[0x10] = puVar10[0x10];
      puVar12[0x11] = uVar3;
      FUN_18000c4f0(param_3,puVar9,param_3 + 0x62);
      FUN_18000c460((undefined8 *)param_1[1],1 - (param_1[1] - (longlong)param_3) / 0x310,local_338)
      ;
      param_1[1] = param_1[1] + 0x310;
      lVar15 = param_1[1];
      for (; param_3 != (undefined8 *)(lVar15 + -0x310); param_3 = param_3 + 0x62) {
        lVar14 = 6;
        puVar9 = param_3;
        puVar11 = local_338;
        do {
          puVar12 = puVar11;
          puVar10 = puVar9;
          uVar3 = puVar12[1];
          uVar4 = puVar12[2];
          uVar5 = puVar12[3];
          *puVar10 = *puVar12;
          puVar10[1] = uVar3;
          uVar3 = puVar12[4];
          uVar6 = puVar12[5];
          puVar10[2] = uVar4;
          puVar10[3] = uVar5;
          uVar4 = puVar12[6];
          uVar5 = puVar12[7];
          puVar10[4] = uVar3;
          puVar10[5] = uVar6;
          uVar3 = puVar12[8];
          uVar6 = puVar12[9];
          puVar10[6] = uVar4;
          puVar10[7] = uVar5;
          uVar4 = puVar12[10];
          uVar5 = puVar12[0xb];
          puVar10[8] = uVar3;
          puVar10[9] = uVar6;
          uVar3 = puVar12[0xc];
          uVar6 = puVar12[0xd];
          puVar10[10] = uVar4;
          puVar10[0xb] = uVar5;
          uVar4 = puVar12[0xe];
          uVar5 = puVar12[0xf];
          puVar10[0xc] = uVar3;
          puVar10[0xd] = uVar6;
          puVar10[0xe] = uVar4;
          puVar10[0xf] = uVar5;
          lVar14 = lVar14 + -1;
          puVar9 = puVar10 + 0x10;
          puVar11 = puVar12 + 0x10;
        } while (lVar14 != 0);
        uVar3 = puVar12[0x11];
        puVar10[0x10] = puVar12[0x10];
        puVar10[0x11] = uVar3;
      }
    }
    else {
      do {
        puVar12 = puVar11;
        puVar10 = param_5;
        uVar3 = puVar10[1];
        uVar4 = puVar10[2];
        uVar5 = puVar10[3];
        *puVar12 = *puVar10;
        puVar12[1] = uVar3;
        uVar3 = puVar10[4];
        uVar6 = puVar10[5];
        puVar12[2] = uVar4;
        puVar12[3] = uVar5;
        uVar4 = puVar10[6];
        uVar5 = puVar10[7];
        puVar12[4] = uVar3;
        puVar12[5] = uVar6;
        uVar3 = puVar10[8];
        uVar6 = puVar10[9];
        puVar12[6] = uVar4;
        puVar12[7] = uVar5;
        uVar4 = puVar10[10];
        uVar5 = puVar10[0xb];
        puVar12[8] = uVar3;
        puVar12[9] = uVar6;
        uVar3 = puVar10[0xc];
        uVar6 = puVar10[0xd];
        puVar12[10] = uVar4;
        puVar12[0xb] = uVar5;
        uVar4 = puVar10[0xe];
        uVar5 = puVar10[0xf];
        puVar12[0xc] = uVar3;
        puVar12[0xd] = uVar6;
        puVar12[0xe] = uVar4;
        puVar12[0xf] = uVar5;
        lVar14 = lVar14 + -1;
        param_5 = puVar10 + 0x10;
        puVar11 = puVar12 + 0x10;
      } while (lVar14 != 0);
      uVar3 = puVar10[0x11];
      puVar12[0x10] = puVar10[0x10];
      puVar12[0x11] = uVar3;
      puVar11 = FUN_18000c4f0(puVar9 + -0x62,puVar9,puVar9);
      param_1[1] = (longlong)puVar11;
      FUN_18000c3c0(param_3,puVar9 + -0x62,puVar9);
      puVar9 = param_3;
      if (param_3 != param_3 + 0x62) {
        do {
          lVar15 = 6;
          puVar11 = local_338;
          puVar10 = puVar9;
          do {
            puVar13 = puVar10;
            puVar12 = puVar11;
            uVar3 = puVar12[1];
            uVar4 = puVar12[2];
            uVar5 = puVar12[3];
            *puVar13 = *puVar12;
            puVar13[1] = uVar3;
            uVar3 = puVar12[4];
            uVar6 = puVar12[5];
            puVar13[2] = uVar4;
            puVar13[3] = uVar5;
            uVar4 = puVar12[6];
            uVar5 = puVar12[7];
            puVar13[4] = uVar3;
            puVar13[5] = uVar6;
            uVar3 = puVar12[8];
            uVar6 = puVar12[9];
            puVar13[6] = uVar4;
            puVar13[7] = uVar5;
            uVar4 = puVar12[10];
            uVar5 = puVar12[0xb];
            puVar13[8] = uVar3;
            puVar13[9] = uVar6;
            uVar3 = puVar12[0xc];
            uVar6 = puVar12[0xd];
            puVar13[10] = uVar4;
            puVar13[0xb] = uVar5;
            uVar4 = puVar12[0xe];
            uVar5 = puVar12[0xf];
            puVar13[0xc] = uVar3;
            puVar13[0xd] = uVar6;
            puVar13[0xe] = uVar4;
            puVar13[0xf] = uVar5;
            lVar15 = lVar15 + -1;
            puVar11 = puVar12 + 0x10;
            puVar10 = puVar13 + 0x10;
          } while (lVar15 != 0);
          uVar3 = puVar12[0x11];
          puVar9 = puVar9 + 0x62;
          puVar13[0x10] = puVar12[0x10];
          puVar13[0x11] = uVar3;
        } while (puVar9 != param_3 + 0x62);
      }
    }
  }
  *param_2 = (lVar16 / 0x310) * 0x310 + *param_1;
  return param_2;
}

