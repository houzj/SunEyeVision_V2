// rea decompile_all
// name: FUN_1800048f0
// address: 0x1800048f0
// body: available
// range: 0x1800048f0-0x180004a48 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 * FUN_1800048f0(longlong param_1,char *param_2)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  int iVar3;
  char *_Str1;
  undefined8 *puVar4;
  void *_Dst;
  longlong *plVar5;
  longlong lVar6;
  undefined8 *puVar8;
  longlong lVar7;
  
  puVar8 = (undefined8 *)0x0;
  puVar4 = *(undefined8 **)(param_1 + 0x70);
  puVar2 = puVar8;
  do {
    puVar1 = puVar4;
    if (puVar1 == (undefined8 *)0x0) {
LAB_180004950:
      puVar4 = (undefined8 *)
               (**(code **)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x188) + 0x10))();
      if (puVar4 != (undefined8 *)0x0) {
        *puVar4 = tinyxml2::XMLAttribute::vftable;
        *(undefined4 *)(puVar4 + 1) = 0;
        puVar4[2] = 0;
        puVar4[3] = 0;
        *(undefined4 *)(puVar4 + 4) = 0;
        puVar4[5] = 0;
        puVar4[6] = 0;
        *(undefined4 *)(puVar4 + 7) = 0;
        puVar4[8] = 0;
        puVar4[9] = 0;
        puVar8 = puVar4;
      }
      plVar5 = (longlong *)(*(longlong *)(param_1 + 8) + 0x188);
      puVar8[9] = plVar5;
      (**(code **)(*plVar5 + 0x20))();
      if (puVar2 == (undefined8 *)0x0) {
        *(undefined8 **)(param_1 + 0x70) = puVar8;
      }
      else {
        puVar2[8] = puVar8;
      }
      if ((*(uint *)(puVar8 + 1) & 0x200) != 0) {
        operator_delete__((void *)puVar8[2]);
      }
      *(undefined4 *)(puVar8 + 1) = 0;
      puVar8[2] = 0;
      puVar8[3] = 0;
      lVar6 = -1;
      do {
        lVar7 = lVar6;
        lVar6 = lVar7 + 1;
      } while (param_2[lVar6] != '\0');
      _Dst = operator_new__(lVar7 + 2);
      puVar8[2] = _Dst;
      memcpy(_Dst,param_2,lVar7 + 2);
      *(undefined4 *)(puVar8 + 1) = 0x200;
      puVar8[3] = puVar8[2] + lVar6;
      return puVar8;
    }
    _Str1 = (char *)FUN_180003340((uint *)(puVar1 + 1));
    if ((_Str1 == param_2) || (iVar3 = strncmp(_Str1,param_2,0x7fffffff), iVar3 == 0)) {
      if (puVar1 != (undefined8 *)0x0) {
        return puVar1;
      }
      goto LAB_180004950;
    }
    puVar4 = (undefined8 *)puVar1[8];
    puVar2 = puVar1;
  } while( true );
}

