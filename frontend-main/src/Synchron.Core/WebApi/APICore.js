export const SetData = async (fecther,setter) => {
        let fetchData = await fecther();
        setter(fetchData);
  }