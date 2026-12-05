// rea decompile_all
// name: FUN_1800384d0
// address: 0x1800384d0
// body: available
// range: 0x1800384d0-0x180038831 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_1800384d0(undefined8 *param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  uint uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *_Memory;
  undefined8 *_Memory_00;
  int iVar13;
  undefined8 *local_res10;
  undefined8 *local_res18;
  
  puVar10 = (undefined8 *)0x0;
  local_res18 = (undefined8 *)0x0;
  local_res10 = (undefined8 *)0x0;
  puVar8 = puVar10;
  _Memory = puVar10;
  _Memory_00 = puVar10;
  iVar13 = 0;
  if (DAT_18005f2e8 != 0) {
    FUN_180038840(&local_res18,&local_res10);
    _Memory_00 = local_res18;
    _Memory = local_res10;
    puVar11 = puVar10;
    puVar9 = local_res18;
    puVar7 = local_res10;
    if (local_res18 == (undefined8 *)0x0) {
      for (; puVar8 = puVar10, iVar13 = 0, puVar7 != (undefined8 *)0x0;
          puVar7 = (undefined8 *)puVar7[1]) {
        puVar8 = (undefined8 *)FUN_18003ef84(0x1c8);
        if (puVar8 == (undefined8 *)0x0) goto LAB_1800387d6;
        memset(puVar8,0,0x1c8);
        *(undefined4 *)(puVar8 + 1) = *(undefined4 *)((longlong)puVar7 + 0x6c);
        uVar6 = *(uint *)(puVar7 + 0xb);
        if (8 < uVar6) {
          uVar6 = 8;
        }
        *(uint *)((longlong)puVar8 + 0x194) = uVar6;
        memcpy(puVar8 + 0x33,puVar7 + 10,(ulonglong)uVar6);
        *(undefined4 *)(puVar8 + 0x34) = *(undefined4 *)((longlong)puVar7 + 100);
        *puVar8 = 0;
        _snprintf((char *)((longlong)puVar8 + 0xc),0x104,"%s");
        _snprintf((char *)(puVar8 + 0x22),0x84,"%s");
        if (puVar7[3] != 0) {
          FUN_180038bc0(puVar7[3],puVar8 + 0x35);
        }
        if (puVar7[0x1a] != 0) {
          FUN_180038bc0(puVar7[0x1a],puVar8 + 0x36);
        }
        if (puVar7[0x23] != 0) {
          puVar9 = (undefined8 *)FUN_18003ef84(0x28,&DAT_18005ec89);
          puVar8[0x37] = puVar9;
          if (puVar9 != (undefined8 *)0x0) {
            *puVar9 = 0;
            puVar9[1] = 0;
            puVar9[2] = 0;
            puVar9[3] = 0;
            puVar9[4] = 0;
            lVar1 = puVar7[0x23];
            lVar2 = puVar8[0x37];
            uVar3 = *(undefined4 *)(lVar1 + 0xc);
            uVar4 = *(undefined4 *)(lVar1 + 0x10);
            uVar5 = *(undefined4 *)(lVar1 + 0x14);
            *(undefined4 *)(lVar2 + 8) = *(undefined4 *)(lVar1 + 8);
            *(undefined4 *)(lVar2 + 0xc) = uVar3;
            *(undefined4 *)(lVar2 + 0x10) = uVar4;
            *(undefined4 *)(lVar2 + 0x14) = uVar5;
            *(undefined4 *)((longlong)puVar8 + 0x1a4) = 1;
          }
        }
        puVar9 = puVar8;
        puVar12 = puVar8;
        if ((puVar10 != (undefined8 *)0x0) &&
           (puVar9 = puVar10, puVar12 = (undefined8 *)0x0, puVar11 != (undefined8 *)0x0)) {
          *puVar11 = puVar8;
          puVar12 = puVar8;
        }
        puVar10 = puVar9;
        puVar11 = puVar12;
      }
    }
    else {
      do {
        puVar7 = (undefined8 *)FUN_18003ef84(0x1c8);
        if (puVar7 == (undefined8 *)0x0) goto LAB_1800387d6;
        memset(puVar7,0,0x1c8);
        *(undefined4 *)(puVar7 + 1) = *(undefined4 *)(puVar9 + 0x34);
        *(undefined4 *)((longlong)puVar7 + 0x1a4) = *(undefined4 *)(puVar9 + 0x35);
        uVar6 = *(uint *)((longlong)puVar9 + 0x194);
        if (8 < *(uint *)((longlong)puVar9 + 0x194)) {
          uVar6 = 8;
        }
        *(uint *)((longlong)puVar7 + 0x194) = uVar6;
        memcpy(puVar7 + 0x33,puVar9 + 0x33,(ulonglong)uVar6);
        *(undefined4 *)(puVar7 + 0x34) = *(undefined4 *)((longlong)puVar9 + 0x1a4);
        *puVar7 = 0;
        _snprintf((char *)((longlong)puVar7 + 0xc),0x104,"%s");
        _snprintf((char *)(puVar7 + 0x22),0x84,"%s");
        FUN_1800389b0(puVar9 + 0x37,puVar7 + 0x35);
        FUN_1800389b0(puVar9 + 0x3d,puVar7 + 0x36);
        FUN_1800389b0(puVar9 + 0x43,puVar7 + 0x37);
        FUN_180038ab0(puVar9 + 0x33,_Memory,puVar7 + 0x38);
        puVar8 = puVar7;
        puVar12 = puVar7;
        if ((puVar10 != (undefined8 *)0x0) &&
           (puVar8 = puVar10, puVar12 = puVar11, puVar11 != (undefined8 *)0x0)) {
          *puVar11 = puVar7;
          puVar12 = puVar7;
        }
        puVar9 = (undefined8 *)*puVar9;
        puVar10 = puVar8;
        puVar11 = puVar12;
        iVar13 = 0;
      } while (puVar9 != (undefined8 *)0x0);
    }
  }
LAB_1800387e9:
  free(_Memory_00);
  free(_Memory);
  if (iVar13 != 0) {
    FUN_180038400(puVar8);
    return iVar13;
  }
  *param_1 = puVar8;
  return 0;
LAB_1800387d6:
  puVar8 = puVar10;
  iVar13 = -1;
  goto LAB_1800387e9;
}

